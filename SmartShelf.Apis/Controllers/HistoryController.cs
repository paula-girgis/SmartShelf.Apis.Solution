using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartShelf.Apis.Dtos;
using SmartShelf.Apis.Errors;
using SmartShelf.Core.Entities;
using SmartShelf.Repository.Data.Context;

namespace SmartShelf.Apis.Controllers
{

    public class HistoryController : ApiBaseController
    {
        private readonly ApplicationDbContext context;

        public HistoryController(ApplicationDbContext context)
        {
            this.context = context;
        }

        #region Add to History
        [HttpPost("add")]
        public async Task<IActionResult> AddBookToHistory([FromBody] AddHistoryRequest request)
        {
            if (!IsCurrentUser(request.UserId)) return Forbid();

            if (string.IsNullOrEmpty(request.UserId) || string.IsNullOrEmpty(request.BookId))
            {
                return BadRequest(new { statusCode = 400, message = "UserId and BookId are required." });
            }

            var user = await context.Users.FindAsync(request.UserId);
            var book = await context.Books.FindAsync(request.BookId);

            if (user == null || book == null)
                return NotFound(new { statusCode = 404, message = "User or Book not found." });

            var historyEntry = new History
            {
                UserId = request.UserId,
                BookId = request.BookId,
                OpenedAt = DateTime.UtcNow
            };

            await context.History.AddAsync(historyEntry);
            await context.SaveChangesAsync();

            return Ok(new { message = "Book added to history successfully." });
        }

        #endregion

        #region GetUserHistory

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserHistory(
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

            var historyQuery = context.History
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.OpenedAt)
                .Include(h => h.Book).ThenInclude(b => b.Category)
                .Select(h => new
                {
                    Id = h.Book.Id,
                    Name = h.Book.Name,
                    Author = h.Book.Author,
                    Description = h.Book.Description,
                    FileURL = h.Book.FileUrl,
                    CategoryName = h.Book.Category.Name,
                    PublishedYear = h.Book.PublishedYear,
                    AverageRating = h.Book.AverageRating,
                    NumPages = h.Book.NumPages,
                    LinkBook = h.Book.LinkBook,
                    isFavorite = favoriteBookIds.Contains(h.Book.Id),
                    OpenedAt = h.OpenedAt
                })
                .AsNoTracking();

            var totalCount = await historyQuery.CountAsync();
            if (totalCount == 0)
                return NotFound(new ApiErrorResponse(404, $"No history found for user '{userId}'"));

            var history = await historyQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var response = new
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                History = history
            };

            return Ok(response);
        }

        #endregion



    }


}
