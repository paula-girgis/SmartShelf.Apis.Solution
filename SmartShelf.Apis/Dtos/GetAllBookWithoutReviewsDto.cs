using SmartShelf.Core.Entities;

namespace SmartShelf.Apis.Dtos
{
    public class GetAllBookWithoutReviewsDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
        public string FileURL { get; set; }
        public string CategoryName { get; set; }
        public int PublishedYear { get; set; }
        public double AverageRating { get; set; }
        public int NumPages { get; set; }
        public string LinkBook { get; set; }
        public bool isFavorite { get; set; }



    }
}
