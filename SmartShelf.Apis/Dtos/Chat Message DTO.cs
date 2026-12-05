using System.ComponentModel.DataAnnotations;

namespace SmartShelf.Apis.Dtos
{
    public class ChatMessageDto
    {
        [Required]
        public string SenderId { get; set; }

        [Required]
        public string ReceiverId { get; set; }

        [Required]
        public string Message { get; set; }

        public DateTime SentAt { get; set; }
    }

}
