using System.ComponentModel.DataAnnotations;

namespace SmartShelf.Apis.Dtos
{
    public class UpdateProfileDto
    {
        public string NewName { get; set; }
        public IFormFile? NewProfilePicture { get; set; }
    }

}
