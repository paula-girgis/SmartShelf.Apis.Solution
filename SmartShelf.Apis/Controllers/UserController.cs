using SmartShelf.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using SmartShelf.Apis.Dtos;
using SmartShelf.Apis.Errors;
using SmartShelf.Core.Entities;
using SmartShelf.Core.Interfaces;
using SmartShelf.Repository.Data.Context;

namespace SmartShelf.Apis.Controllers
{

    public class UserController : ApiBaseController
    {
        private readonly IGenericRepository<User> UserRepo;
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signinManager;
        private readonly IEmailService emailService;
        private readonly IPhotoService photoService;
        private readonly IConfiguration configuration;

        public UserController(IGenericRepository<User> userRepo,
                                    ApplicationDbContext dbContext,
                                   UserManager<User> userManager,
                                   SignInManager<User> signInManager,
                                   IEmailService emailService, IPhotoService photoService, IConfiguration configuration
                                   )
        {
            UserRepo = userRepo;
            //this.auth = auth;
            this.dbContext = dbContext;
            this.userManager = userManager;
            this.signinManager = signInManager;
            this.emailService = emailService;
            this.photoService = photoService;
            this.configuration = configuration;
        }

        #region get-all-users
        [HttpGet("getall")]

        public async Task<IActionResult> GetUsers()
        {
            if (await userManager.GetUserAsync(User) is not { IsAdmin: true }) return Forbid();


            var users = await UserRepo.GetAllAsync();

            if (!users.Any())
            {
                return NotFound(new ApiErrorResponse(404));
            }
            return Ok(users.Select(user => new { user.Id, user.UserName, user.Email, user.ProfilePicture, user.IsAdmin }));
        }
        #endregion

        #region register
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] RegisterDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (!Uri.TryCreate(configuration["EmailSetting:ConfirmationUrl"], UriKind.Absolute, out var confirmationUrl)
                    || confirmationUrl.Scheme != Uri.UriSchemeHttps)
                    return StatusCode(503, new ApiErrorResponse(503, "Email confirmation is unavailable."));

                var isExist = await userManager.FindByEmailAsync(request.Email);
                if (isExist is not null)
                    return BadRequest(new ApiErrorResponse(400, "This email address is already in use"));

                var user = new User()
                {
                    Email = request.Email,
                    PhoneNumber = request.Phone,
                    UserName = request.Username,
                    IsAdmin = false,
                    ProfilePicture = await photoService.UploadImageAsync(request?.ProfilePicture)
                };

                var result = await userManager.CreateAsync(user, request.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return BadRequest(new ApiErrorResponse(400, $"Something went wrong: {errors}"));
                }

                var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                var param = new Dictionary<string, string?>
        {
            { "token", token },
            { "email", user.Email }
        };
                var callback = QueryHelpers.AddQueryString(confirmationUrl.AbsoluteUri, param);

                await emailService.SendMail(user.Email, "Email Confirmation", $"Click the link below to confirm your email:\r\n{callback}\r\n\r\n");

                return Ok(new
                {
                    message = "Registration successful",
                    userId = user.Id,
                    username = user.UserName,
                    email = user.Email,
                    phone = user.PhoneNumber,
                    isAdmin = user.IsAdmin,
                    profilePicture = user.ProfilePicture
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new ApiErrorResponse(500));
            }
        }

        #endregion


        #region update profile
        [HttpPost("update-profile/{id}")]
        public async Task<IActionResult> UpdateProfile(
    [FromRoute] string id,
    [FromForm] UpdateProfileDto request)
        {
            if (!IsCurrentUser(id)) return Forbid();

            try
            {
                var user = await userManager.FindByIdAsync(id);
                if (user == null) return NotFound("User not found");

                // Update name
                if (!string.IsNullOrWhiteSpace(request.NewName))
                {
                    user.UserName = request.NewName;
                }

                // Update profile picture if provided
                if (request.NewProfilePicture != null)
                {
                    var photoUrl = await photoService.UploadImageAsync(request.NewProfilePicture);
                    if (!string.IsNullOrEmpty(photoUrl))
                    {
                        user.ProfilePicture = photoUrl;
                    }
                }

                var result = await userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return BadRequest(new ApiErrorResponse(400, $"Update failed: {errors}"));
                }

                return Ok(new
                {
                    message = "Profile updated successfully",
                    name = user.UserName,
                    profilePic = user.ProfilePicture
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new ApiErrorResponse(500));
            }
        }

        #endregion

        #region email confirmation
        [AllowAnonymous]
        [HttpGet("emailConfirmation")]
        public async Task<IActionResult> EmailConfirmation([FromQuery] string email, [FromQuery] string token)
        {

            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
                return BadRequest(new ApiErrorResponse(404, "User not found"));
            var isconfirmed = await userManager.ConfirmEmailAsync(user, token);
            if (!isconfirmed.Succeeded)
            {
                Console.WriteLine($"Email confirmation failed. Errors: {string.Join(", ", isconfirmed.Errors.Select(e => e.Description))}");
                return BadRequest(new ApiErrorResponse(400, "An error occurred while confirming your email"));
            }

            return Ok(new { message = "Email verified successfully" });
        }
        #endregion


        #region login
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
                return Unauthorized(new ApiErrorResponse(401, "User not found Check your Email"));

            if (!await userManager.IsEmailConfirmedAsync(user))
                return Unauthorized(new ApiErrorResponse(401, "Please confirm your email first"));

            var result = await signinManager.CheckPasswordSignInAsync(user, loginDto.Password, lockoutOnFailure: true);

            if (!result.Succeeded)
                return Unauthorized(new ApiErrorResponse(401, "Invalid password"));


            await signinManager.SignInAsync(user, isPersistent: false);

            return Ok(new
            {
                message = "Login successful",
                user = new
                {
                    id = user.Id,
                    email = user.Email,
                    username = user.UserName,
                    isAdmin = user.IsAdmin,
                    profilePicture = user.ProfilePicture
                }
            });
        }
        #endregion


        #region upload photo

        [HttpPost("upload-profile-picture")]
        public async Task<IActionResult> UploadProfilePicture(IFormFile file)
        {

            try
            {
                var result = await photoService.UploadImageAsync(file);
                if (string.IsNullOrEmpty(result))
                    return BadRequest("Upload failed");

                return Ok(new { url = result });
            }
            catch (CloudinaryUploadException error)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    message = "The image provider rejected the upload.",
                    providerStatus = error.ProviderStatus,
                    reason = error.Reason
                });
            }
        }
        #endregion
    }
}