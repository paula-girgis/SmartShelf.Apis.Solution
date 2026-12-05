using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartShelf.Apis.Dtos;
using SmartShelf.Apis.Errors;
using SmartShelf.Core.Entities;
using SmartShelf.Core.Interfaces;
using SmartShelf.Repository.Repositories;

namespace SmartShelf.Apis.Controllers
{

    public class ReviewsController : ApiBaseController
    {
        private readonly IGenericRepository<Review> reviewRepo;

        public ReviewsController(IGenericRepository<Review> reviewRepo)
        {
            this.reviewRepo = reviewRepo;
        }

        #region Add Review

        [HttpPost]
        public async Task<IActionResult> AddReview([FromBody] ReviewDto model)
        {
            if (!IsCurrentUser(model.UserId)) return Forbid();

            if (!ModelState.IsValid)
                return BadRequest(new ApiErrorResponse(400, "Invalid review data"));

            var review = new Review
            {
                UserId = model.UserId,
                BookId = model.BookId,
                Rating = model.Rating
            };

            await reviewRepo.AddAsync(review);
            return Ok(new { message = "Review added successfully" });

        }
        #endregion

        #region GetAllReviews

        [HttpGet]
        public async Task<IActionResult> GetAllReviews(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Max(pageSize, 1);

            var reviews = await reviewRepo.GetAllAsync();
            if (reviews == null || !reviews.Any())
                return NotFound(new ApiErrorResponse(404, "Reviews not found"));

            var pagedReviews = reviews
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new { t.UserId, t.BookId, t.Rating });

            return Ok(new
            {
                TotalCount = reviews.Count(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(reviews.Count() / (double)pageSize),
                Reviews = pagedReviews
            });
        }

        #endregion


        #region get all by user id
        [HttpGet("/{UserId}")]
        public async Task<IActionResult> GetAllReviews([FromRoute]  string UserId)
        {
            var review = await reviewRepo.GetAllAsync();
            if (review == null)
                return NotFound(new ApiErrorResponse(404, "Reviews not found"));
            var response = review
                .Where(t => t.UserId == UserId)
                .Select(t => new
            {
                UserId = t.UserId,
                BookId = t.BookId,
                Rating = t.Rating
            });
            return Ok(response);
        }
        #endregion


    }
}
