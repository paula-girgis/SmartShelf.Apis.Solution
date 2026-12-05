using System.ComponentModel.DataAnnotations;

namespace SmartShelf.Apis.Dtos
{
    public class ContactAdminDto
    {
        [Required]
        public string Message { get; set; }

        [Required]
        public string UserId { get; set; }
    }

}
