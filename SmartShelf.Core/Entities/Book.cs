using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Core.Entities
{
    public class Book
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
        public string FileUrl { get; set; }

        // New Attributes
        public int PublishedYear { get; set; }
        public double AverageRating { get; set; }
        public int NumPages { get; set; }
        public string? LinkBook { get; set; }

        public Category Category { get; set; }
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<History> History { get; set; } = new List<History>();
    }
}
