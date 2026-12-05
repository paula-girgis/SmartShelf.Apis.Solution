using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class Message : BaseEntity
    {
        public string? SenderUserId { get; set; }
        public string? ReceiverAdminId { get; set; }

        public string Content { get; set; }
        public DateTime SentAt { get; set; } = DateTime.Now;

        public User SenderUser { get; set; }

    }

}
