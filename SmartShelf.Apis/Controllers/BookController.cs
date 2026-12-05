using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartShelf.Apis.Dtos;
using SmartShelf.Apis.Errors;
using SmartShelf.Core.Entities;
using SmartShelf.Core.Interfaces;
using SmartShelf.Repository.Data.Context;
using System.Linq;

namespace SmartShelf.Apis.Controllers
{

    public class BookController : ApiBaseController
    {
        private readonly IBookRepository bookRepo;
        private readonly IGenericRepository<Category> categoryRepo;
        private readonly ApplicationDbContext context;
        private readonly AdminHelper _adminHelper;

        public BookController(IBookRepository  _bookRepo,IGenericRepository<Category> categoryRepo,ApplicationDbContext context, AdminHelper adminHelper)
        {
            bookRepo = _bookRepo;
            this.categoryRepo = categoryRepo;
            this.context = context;
            _adminHelper = adminHelper;
        }

        #region Create book

        [HttpPost("Create/{UserId}/{CategoryId}")]
        public async Task<IActionResult> CreateBook([FromRoute] string UserId, int CategoryId , [FromBody] BookDto model)
        {
            if (!IsCurrentUser(UserId)) return Forbid();

            if (!await _adminHelper.IsUserAdminAsync(UserId))
                return BadRequest(new ApiErrorResponse(401, "You are not authorized"));

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var category = await categoryRepo.GetByIdAsync(CategoryId);
            if (category == null)
                return NotFound($"Category with ID {CategoryId} does not exist.");

            var book = new Book()
            {
                Id = Guid.NewGuid().ToString("N").Substring(0, 20),
                Author = model.Author,
                Name = model.Name,
                Description = model.Description,
                CategoryId = CategoryId, // take from route instead of model
                FileUrl = model.FileURL,
                PublishedYear = model.PublishedYear,
                AverageRating = model.AverageRating,
                NumPages = model.NumPages,
                LinkBook = model.LinkBook
            };

            await bookRepo.AddAsync(book);
            return Ok("Book is added successfully");
        }

        #endregion

        #region GetById
        [HttpGet("get/{id}/{userId}")]
        public async Task<IActionResult> GetBookById(string id, [FromRoute] string userId)
        {
            if (!IsCurrentUser(userId)) return Forbid();

            var userFav = await context.Favorites.Where(f => f.UserId == userId).Select(f => f.BookId).ToListAsync();
            var isExist = await bookRepo.GetByIdWithCategoryAsync(id);
            if (isExist == null)
                return NotFound(new ApiErrorResponse(404));
            var dto = new
            {
                Id = isExist.Id,
                Name = isExist.Name,
                Author = isExist.Author,
                Description = isExist.Description,
                FileURL = isExist.FileUrl,
                CategoryName = isExist.Category.Name,
                PublishedYear = isExist.PublishedYear,
                AverageRating = isExist.AverageRating,
                NumPages = isExist.NumPages,
                LinkBook = isExist.LinkBook,
                isFavorite= userFav.Contains(isExist.Id)
            };
            return Ok(dto);
        }

        #endregion


        #region GetBooksByName
        [HttpGet("BookName/{bookName}/{userId}")]
        public async Task<IActionResult> GetBooksByName(
       [FromRoute] string bookName,
       [FromRoute] string userId,
       [FromQuery] int pageNumber = 1,
       [FromQuery] int pageSize = 10)
        {
            if (!IsCurrentUser(userId)) return Forbid();

            if (string.IsNullOrWhiteSpace(bookName))
                return BadRequest(new ApiErrorResponse(400, "Book name must be provided."));

            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;

            var userFav = await context.Favorites.Where(f => f.UserId == userId).Select(f => f.BookId).ToListAsync();

            var booksQuery = context.Books
                .AsNoTracking()
                .Where(b => EF.Functions.Like(b.Name, $"%{bookName}%"))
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
                    isFavorite = userFav.Contains(b.Id)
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

        #region GetAll
        [HttpGet("GetAll/{userId}")]
        public async Task<ActionResult<IEnumerable<GetAllBookWithoutReviewsDto>>> GetAll([FromRoute] string userId,[FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (!IsCurrentUser(userId)) return Forbid();

            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;

            var UserFav = await context.Favorites.Where(f => f.UserId == userId)
    .Select(f => f.BookId).ToListAsync();
            var booksQuery = context.Books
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
                    isFavorite = UserFav.Contains(b.Id)

                });

            var totalCount = await booksQuery.CountAsync();

            var books = await booksQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            if (!books.Any())
                return NotFound(new ApiErrorResponse(404));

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


        #region get 5 random books

        [HttpGet("GetRandomBooks/{userId}")]
        public async Task<ActionResult<GetAllBookWithoutReviewsDto>> GetRandomBooks([FromRoute] string userId)
        {
            if (!IsCurrentUser(userId)) return Forbid();

            var UserFav = await context.Favorites.Where(f => f.UserId == userId)
    .Select(f => f.BookId).ToListAsync();
            var books = await context.Books
                .OrderBy(b => Guid.NewGuid())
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
                    isFavorite = UserFav.Contains(b.Id)

                })
                .Take(5)
                .ToListAsync();

            if (books == null || books.Count == 0)
                return NotFound(new ApiErrorResponse(404));

            return Ok(books);
        }

#endregion

        #region get 15 top rated books
        [HttpGet("GetTopRatedBooks/{userId}")]
        public async Task<ActionResult<IEnumerable<GetAllBookWithoutReviewsDto>>> GetTopRatedBooks([FromRoute]string userId)
        {
            if (!IsCurrentUser(userId)) return Forbid();

            var UserFav = await context.Favorites.Where(f => f.UserId == userId)
    .Select(f => f.BookId).ToListAsync();
            var books = await context.Books
                .Where(b => b.AverageRating >= 4.5 && b.AverageRating <= 5.0)
                .OrderByDescending(b => b.AverageRating)
                .ThenBy(b => b.Name) // Optional: Secondary sort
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
                    isFavorite= UserFav.Contains(b.Id)
                })
                .Take(15)
                .ToListAsync();

            if (books == null || books.Count == 0)
                return NotFound(new ApiErrorResponse(404, "No highly-rated books found"));

            return Ok(books);
        }


        #endregion

        #region get 15 top rated book (UserCategory)
        [HttpGet("GetTopBooksByUserCategories/{userId}")]
        public async Task<ActionResult<IEnumerable<GetAllBookWithoutReviewsDto>>> GetTopBooksByUserCategories(string userId)
        {
            if (!IsCurrentUser(userId)) return Forbid();

            // Step 1: Get the user's 3 preferred category IDs
            var UserFav = await context.Favorites.Where(f => f.UserId == userId)
    .Select(f => f.BookId).ToListAsync();
            var categoryIds = await context.UserCategories
                .Where(uc => uc.UserId == userId)
                .Select(uc => uc.CategoryId)
                .Take(3) // Assumption: User has 3 categories
                .ToListAsync();

            if (categoryIds.Count == 0)
                return NotFound(new ApiErrorResponse(404, "User has no preferred categories."));

            // Step 2: For each category, get top 5 books
            var topBooks = new List<GetAllBookWithoutReviewsDto>();

            foreach (var categoryId in categoryIds)
            {
                var books = await context.Books
                    .Where(b => b.CategoryId == categoryId)
                    .OrderByDescending(b => b.AverageRating)
                    .Take(5)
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
                        isFavorite=UserFav.Contains(b.Id)
                    })
                    .AsNoTracking()
                    .ToListAsync();

                topBooks.AddRange(books);
            }

            if (topBooks.Count == 0)
                return NotFound(new ApiErrorResponse(404, "No top-rated books found for user’s categories."));

            return Ok(topBooks);
        }

        #endregion

        #region GetBooksByCategoryName

        [HttpGet("CategoryName/{categoryName}/{userId}")]
        public async Task<IActionResult> GetBooksByCategoryName(
            [FromRoute] string categoryName,
            [FromRoute] string userId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            if (!IsCurrentUser(userId)) return Forbid();

            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;
            var UserFav = await context.Favorites.Where(f => f.UserId == userId)
    .Select(f => f.BookId).ToListAsync();

            var category = await context.Categories
                .FirstOrDefaultAsync(c => c.Name == categoryName);

            if (category == null)
                return NotFound(new ApiErrorResponse(404, $"Category with name '{categoryName}' does not exist."));

            var booksQuery = context.Books
                .Where(b => b.CategoryId == category.Id)
                .Select(b => new GetAllBookWithoutReviewsDto
                {
                    Id = b.Id,
                    Name = b.Name,
                    CategoryName = b.Category.Name,
                    Author = b.Author,
                    Description = b.Description,
                    FileURL = b.FileUrl,
                    PublishedYear = b.PublishedYear,
                    AverageRating = b.AverageRating,
                    NumPages = b.NumPages,
                    LinkBook = b.LinkBook,
                    isFavorite=UserFav.Contains(b.Id),
                })
                .AsNoTracking();

            var totalCount = await booksQuery.CountAsync();

            var books = await booksQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            if (!books.Any())
                return NotFound(new ApiErrorResponse(404, $"No books found in category '{categoryName}' on page {pageNumber}."));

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

        private async Task<bool> IsFavAsync(string userId, string bookId)
        {
            var userFav = await context.Favorites.Where(f => f.UserId == userId).Select(f => f.BookId).ToListAsync();
            return userFav.Contains(bookId);
        }
    }
}
