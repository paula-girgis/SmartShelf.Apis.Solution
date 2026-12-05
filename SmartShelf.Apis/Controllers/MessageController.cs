using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartShelf.Apis.Dtos;
using SmartShelf.Apis.Errors;
using SmartShelf.Core.Entities;
using SmartShelf.Core.Interfaces;
using SmartShelf.Repository.Data.Context;
using System.Security.Claims;
namespace SmartShelf.Apis.Controllers
{
    public class MessageController : ApiBaseController
    {
        private readonly IGenericRepository<User> userRepo;
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;
        private readonly IEmailService emailService;
        private readonly IPhotoService photoService;

        public MessageController(IGenericRepository<User> userRepo,
                                 ApplicationDbContext dbContext,
                                 UserManager<User> userManager,
                                 SignInManager<User> signInManager,
                                 IEmailService emailService,
                                 IPhotoService photoService)
        {
            this.userRepo = userRepo;
            this.dbContext = dbContext;
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.emailService = emailService;
            this.photoService = photoService;
        }

        #region Helper Methods

        private async Task<User?> GetUserByIdAsync(string userId) =>
            await userManager.FindByIdAsync(userId);

        private async Task<List<User>> GetAdminsAsync() =>
            await userManager.Users.Where(u => u.IsAdmin).ToListAsync();


        private async Task<IActionResult> ValidateUserAsync(string userId)
        {
            var user = await GetUserByIdAsync(userId);
            return user == null
                ? NotFound(new ApiErrorResponse(404, "User not found"))
                : Ok(user);
        }

        private async Task<List<Message>> GetChatMessages(string userId, List<string> adminIds)
        {
            return await dbContext.Messages
                .Where(m =>
                    (m.SenderUserId == userId && adminIds.Contains(m.ReceiverAdminId)) ||
                    (adminIds.Contains(m.SenderUserId) && m.ReceiverAdminId == userId))
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }

        #endregion

        #region CHat list
        [HttpGet("api/chat")]
        public async Task<IActionResult> GetChatList([FromQuery] string userId)
        {
            if (!IsCurrentUser(userId)) return Forbid();

            var user = await dbContext.Users.FindAsync(userId);
            if (user == null) return NotFound("User not found");

            if (user.IsAdmin)
            {
                // Admin view: grouped chat list
                var chatUsers = await dbContext.Messages
                    .Where(m => m.ReceiverAdminId == user.Id)
                    .GroupBy(m => m.SenderUserId)
                    .Select(g => new
                    {
                        UserId = g.Key,
                        LastMessage = g.OrderByDescending(m => m.SentAt).FirstOrDefault()
                    })
                    .ToListAsync();

                var result = new List<object>();

                foreach (var chat in chatUsers)
                {
                    var chatUser = await dbContext.Users.FindAsync(chat.UserId);
                    result.Add(new
                    {
                        UserId = chatUser.Id,
                        UserName = chatUser.UserName,
                        ProfilePicture = chatUser.ProfilePicture,
                        LastMessage = chat.LastMessage.Content,
                        TimeStamp = chat.LastMessage.SentAt
                    });
                }

                return Ok(result);
            }
            else
            {
                // User view: all messages with only the single admin
                var adminIds = dbContext.Users.Where(account => account.IsAdmin).Select(account => account.Id);

                var messages = await dbContext.Messages
                    .Where(m =>
                        (m.SenderUserId == user.Id && adminIds.Contains(m.ReceiverAdminId)) ||
                        (adminIds.Contains(m.SenderUserId) && m.ReceiverAdminId == user.Id))
                    .OrderBy(m => m.SentAt)
                    .ToListAsync();

                return Ok(messages.Select(m => new
                {
                    m.Id,
                    m.Content,
                    m.SentAt,
                    SenderId = m.SenderUserId,
                    ReceiverId = m.ReceiverAdminId
                }));
            }
        }
        #endregion

        [HttpGet("api/chat/{adminId}/{userId}")]
        public async Task<IActionResult> GetConversation(string adminId, string userId)
        {
            if (!IsCurrentUser(userId) && !IsCurrentUser(adminId)) return Forbid();
            if (await userManager.FindByIdAsync(adminId) is not { IsAdmin: true }) return NotFound();

            var messages = await dbContext.Messages
                .Where(m =>
                    (m.SenderUserId == userId && m.ReceiverAdminId == adminId) ||
                    (m.SenderUserId == adminId && m.ReceiverAdminId == userId))
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            return Ok(messages.Select(m => new
            {
                m.Id,
                m.Content,
                m.SentAt,
                SenderId = m.SenderUserId,
                ReceiverId = m.ReceiverAdminId
            }));
        }



        //        #region Message index
        //        [HttpGet("chat/{userId}")]
        //        public async Task<IActionResult> GetChatView(string userId)
        //        {
        //            var user = await GetUserByIdAsync(userId);
        //            if (user == null)
        //                return NotFound(new ApiErrorResponse(404, "User not found"));

        //            var adminIds = (await GetAdminsAsync()).Select(a => a.Id).ToList();
        //            if (!adminIds.Any())
        //                return NotFound(new ApiErrorResponse(404, "No admin users found"));

        //            // If user is admin: show list of user chats
        //            if (user.IsAdmin)
        //            {
        //                var messages = await dbContext.Messages
        //                    .Where(m => adminIds.Contains(m.SenderUserId) || adminIds.Contains(m.ReceiverAdminId))
        //                    .ToListAsync();

        //                var userChatGroups = messages
        //                    .GroupBy(m => m.SenderUserId == userId ? m.ReceiverAdminId : m.SenderUserId)
        //                    .Select(async g =>
        //                    {
        //                        var userInChat = await GetUserByIdAsync(g.Key);
        //                        var lastMsg = g.OrderByDescending(m => m.SentAt).FirstOrDefault();

        //                        return new
        //                        {
        //                            UserId = userInChat?.Id,
        //                            UserName = userInChat?.UserName,
        //                            ProfilePicture = userInChat?.ProfilePicture,
        //                            LastMessage = lastMsg?.Content,
        //                            Timestamp = lastMsg?.SentAt
        //                        };
        //                    });

        //                var chatSummaries = await Task.WhenAll(userChatGroups);
        //                return Ok(chatSummaries.Where(c => c.UserId != null));
        //            }

        //            // If user is not admin: show full conversation with admins
        //            var userMessages = await GetChatMessages(user.Id, adminIds);

        //            return Ok(userMessages.Select(m => new
        //            {
        //                m.Id,
        //                m.SenderUserId,
        //                m.ReceiverAdminId,
        //                m.Content,
        //                m.SentAt
        //            }));
        //        }
        //        #endregion

        //        #region Get Chat Users
        //        [HttpGet("Get-User-Chats/{userId}")]
        //        public async Task<IActionResult> GetUserChatSummary(string userId, [FromQuery] string senderUserId)
        //        {
        //            var user = await GetUserByIdAsync(userId);
        //            if (user == null)
        //                return NotFound(new ApiErrorResponse(404, "User not found"));

        //            var adminIds = (await GetAdminsAsync()).Select(a => a.Id).ToList();
        //            if (!adminIds.Any())
        //                return NotFound(new ApiErrorResponse(404, "No admin users found"));

        //            if (string.IsNullOrEmpty(senderUserId))
        //                return BadRequest(new ApiErrorResponse(400, "senderUserId is required"));

        //            var lastMessage = await dbContext.Messages
        //                .Where(m =>
        //                    (m.SenderUserId == userId && m.ReceiverAdminId == senderUserId) ||
        //                    (m.SenderUserId == senderUserId && m.ReceiverAdminId == userId))
        //                .OrderByDescending(m => m.SentAt)
        //                .FirstOrDefaultAsync();

        //            return Ok(new
        //            {
        //                user.UserName,
        //                user.ProfilePicture,
        //                LastMessage = lastMessage?.Content
        //            });
        //        }



        //        #endregion

        //        #region Get User Chat with Admins

        //        [HttpGet("user-chat-with-admin/{userId}")]
        //        [HttpGet("get-user-admin-chat/{userId}")] // Alias
        //        public async Task<IActionResult> GetUserChatWithAdmin(string userId)
        //        {
        //            var user = await GetUserByIdAsync(userId);
        //            if (user == null)
        //                return NotFound(new ApiErrorResponse(404, "User not found"));

        //            var adminIds = (await GetAdminsAsync()).Select(a => a.Id).ToList();
        //            if (!adminIds.Any())
        //                return NotFound(new ApiErrorResponse(404, "No admin users found"));

        //            var messages = await GetChatMessages(userId, adminIds);
        //            if (!messages.Any())
        //                return NotFound(new ApiErrorResponse(404, "No chat found between user and admin(s)"));

        //            return Ok(messages.Select(m => new
        //            {
        //                m.Id,
        //                m.SenderUserId,
        //                m.ReceiverAdminId,
        //                m.Content,
        //                m.SentAt
        //            }));
        //        }

        //        #endregion

        #region Send Message to user

        [HttpPost("send-message-to-user")]
        public async Task<IActionResult> AdminReplyToUser([FromBody] ChatMessageDto dto)
        {
            if (!IsCurrentUser(dto.SenderId)) return Forbid();

            var admin = await GetUserByIdAsync(dto.SenderId);
            if (admin == null || !admin.IsAdmin)
                return BadRequest(new ApiErrorResponse(400, "Invalid admin sender"));

            var user = await GetUserByIdAsync(dto.ReceiverId);
            if (user == null)
                return NotFound(new ApiErrorResponse(404, "User not found"));

            var message = new Message
            {
                SenderUserId = admin.Id,
                ReceiverAdminId = user.Id,
                Content = dto.Message,
                SentAt = DateTime.UtcNow
            };

            await dbContext.Messages.AddAsync(message);
            await dbContext.SaveChangesAsync();

            return Ok(new { message = "Reply sent to user successfully." });
        }

        #endregion

        #region Send Message to Admins

        [HttpPost("send-message-to-admin")]
        public async Task<IActionResult> SendMessageToAdmin([FromBody] ContactAdminDto dto)
        {
            if (!IsCurrentUser(dto.UserId)) return Forbid();

            var sender = await GetUserByIdAsync(dto.UserId);
            if (sender == null)
                return NotFound(new ApiErrorResponse(404, "Sender not found"));

            var admins = await GetAdminsAsync();
            if (!admins.Any())
                return NotFound(new ApiErrorResponse(404, "No admin users found"));

            var messages = admins.Select(admin => new Message
            {
                SenderUserId = sender.Id,
                ReceiverAdminId = admin.Id,
                Content = dto.Message,
                SentAt = DateTime.UtcNow
            }).ToList();

            await dbContext.Messages.AddRangeAsync(messages);
            await dbContext.SaveChangesAsync();

            return Ok(new { message = "Message sent to admin(s)." });
        }

        #endregion


        //    }
        //}
    }
}