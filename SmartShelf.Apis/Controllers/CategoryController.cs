using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartShelf.Apis.Errors;
using SmartShelf.Core.Entities;
using SmartShelf.Core.Interfaces;
using SmartShelf.Repository.Data.Context;
using SmartShelf.Apis.Middlewares;
using SmartShelf.Apis.Dtos;


namespace SmartShelf.Apis.Controllers
{
    [AllowAnonymous]
    public class CategoryController : ApiBaseController
    {
        private readonly IGenericRepository<Category> _categoryRepo;
        private readonly ApplicationDbContext _context;

        private readonly AdminHelper _adminHelper;

        public CategoryController(IGenericRepository<Category> categoryRepo,
                                  ApplicationDbContext dbContext , AdminHelper adminHelper)
        {
            _categoryRepo = categoryRepo;  // Assign to private field
            _context = dbContext;
            _adminHelper = adminHelper;
        }


        #region Get All Categories
        [HttpGet]
        public async Task<ActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Max(pageSize, 1);

            var categories = await _categoryRepo.GetAllAsync();
            if (categories == null || !categories.Any())
                return NotFound(new ApiErrorResponse(404));

            var totalCount = categories.Count();
            var pagedCategories = categories
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CategorySummaryDto { Id = c.Id, Name = c.Name });

            return Ok(new
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Categories = pagedCategories
            });
        }


        #endregion

        #region Get Category by ID
        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            return category == null
                ? NotFound(new ApiErrorResponse(404))
                : Ok(new CategorySummaryDto { Id = category.Id, Name = category.Name });
        }

        #endregion


    }

}
