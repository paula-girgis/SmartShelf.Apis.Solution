using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartShelf.Apis.Dtos;
using SmartShelf.Apis.Errors;
using SmartShelf.Core.Entities;
using SmartShelf.Repository.Data.Context;

namespace SmartShelf.Apis.Controllers
{

    public class FavouriteController : ApiBaseController
    {
        private readonly ApplicationDbContext context;

        public FavouriteController(ApplicationDbContext context)
        {
            this.context = context;
        }

        #region Favourite book
        [HttpPost("toggle-favorite")]
        public async Task<IActionResult> ToggleFavorite([FromBody] ToggleFavoriteDto dto)
        {
            if (!IsCurrentUser(dto.UserId)) return Forbid();

            if (string.IsNullOrWhiteSpace(dto.UserId) || dto.BookId == null)
                return BadRequest("Invalid user or book ID.");

            var userExists = await context.Users.AnyAsync(u => u.Id == dto.UserId);
            var bookExists = await context.Books.AnyAsync(b => b.Id == dto.BookId);

            if (!userExists || !bookExists)
                return NotFound("User or Book not found.");

            var existingFavorite = await context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == dto.UserId && f.BookId == dto.BookId);

            if (existingFavorite != null)
            {
                // ❌ Remove favorite
                context.Favorites.Remove(existingFavorite);
                await context.SaveChangesAsync();
                return Ok("Book removed from favorites.");
            }
            else
            {
                // ✅ Add to favorites
                var favorite = new Favorite
                {
                    UserId = dto.UserId,
                    BookId = dto.BookId
                };
                await context.Favorites.AddAsync(favorite);
                await context.SaveChangesAsync();
                return Ok("Book added to favorites.");
            }
        }

        #endregion

        #region GetAllFavorites


        [HttpGet("favorites/{userId}")]
        public async Task<IActionResult> GetUserFavoriteBooks(
            [FromRoute] string userId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (!IsCurrentUser(userId)) return Forbid();

            if (string.IsNullOrWhiteSpace(userId))
                return BadRequest(new ApiErrorResponse(400, "User ID must be provided."));

            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Max(pageSize, 1);

            var userExists = await context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
                return NotFound(new ApiErrorResponse(404, $"User with ID '{userId}' not found."));

            var favoriteBookIds = await context.Favorites
                .Where(f => f.UserId == userId)
                .Select(f => f.BookId)
                .ToListAsync();

            if (!favoriteBookIds.Any())
                return NotFound(new ApiErrorResponse(404, $"No favorite books found for user '{userId}'"));

            var booksQuery = context.Books
                .AsNoTracking()
                .Where(b => favoriteBookIds.Contains(b.Id))
                .Include(b => b.Category)
                .Select(b => new GetAllBookWithoutReviewsDto
                {
                    Id = b.Id,
                    Name = b.Name,
                    Author = b.Author,
                    Description = b.Description,
                    FileURL = b.FileUrl,
                    CategoryName = b.Category.Name,
                    PublishedYear = b.PublishedYear,
                    AverageRating = b.AverageRating,
                    NumPages = b.NumPages,
                    LinkBook = b.LinkBook,
                    isFavorite = true // since these are all favorites
                });

            var totalCount = await booksQuery.CountAsync();

            var books = await booksQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var response = new
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Books = books
            };

            return Ok(response);
        }



        #endregion

    }
}
