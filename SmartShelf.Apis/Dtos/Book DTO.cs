using SmartShelf.Core.Entities;

namespace SmartShelf.Apis.Dtos
{
    public class BookDto
    {
        //public string Id { get; set; }  // Capitalized to match standard naming
        public string Name { get; set; }
       // public int CategoryId { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
        public string FileURL { get; set; }

        // New Attributes
        public int PublishedYear { get; set; }
        public double AverageRating { get; set; }
        public int NumPages { get; set; }
        public string? LinkBook { get; set; }


    }

}
