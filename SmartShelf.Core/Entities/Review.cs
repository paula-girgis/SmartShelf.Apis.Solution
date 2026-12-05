using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class Review : BaseEntity
    {
        public string UserId { get; set; }
        public string BookId { get; set; }

        public int? Rating { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User User { get; set; }
        public Book Book { get; set; }
    }
}
