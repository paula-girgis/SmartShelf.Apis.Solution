using System.ComponentModel.DataAnnotations;

namespace SmartShelf.Apis.Dtos
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }




        [Phone]
        public string Phone { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; } = null!;
        public IFormFile? ProfilePicture { get; set; }  // 👈 the uploaded image

    }

}
