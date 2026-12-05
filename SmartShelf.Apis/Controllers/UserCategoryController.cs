using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartShelf.Apis.Dtos;
using SmartShelf.Core.Entities;
using SmartShelf.Repository.Data.Context;

namespace SmartShelf.Apis.Controllers
{

    public class UserCategoryController : ApiBaseController
    {
        private readonly ApplicationDbContext context;

        public UserCategoryController(ApplicationDbContext context)
        {
            this.context = context;
        }

        #region select user Category
        [HttpPost("select-categories")]
        public async Task<IActionResult> SaveUserFavoriteCategories([FromBody] UserCategorySelectionDto dto)
        {
            if (!IsCurrentUser(dto.UserId)) return Forbid();

            if (dto.CategoryIds == null || !dto.CategoryIds.Any())
                return BadRequest("No category IDs provided.");

            if (dto.CategoryIds.Count != 3)
                return BadRequest("You must select exactly three categories.");

            var userExists = await context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
                return NotFound($"User with ID {dto.UserId} not found.");

            var alreadySelected = await context.UserCategories
                .AnyAsync(uc => uc.UserId == dto.UserId);

            if (alreadySelected)
                return BadRequest("Favorite categories have already been selected.");

            var validCategoryIds = await context.Categories
                .Where(c => dto.CategoryIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync();

            var invalidCategoryIds = dto.CategoryIds.Except(validCategoryIds).ToList();
            if (invalidCategoryIds.Any())
            {
                return BadRequest($"The following category IDs are invalid: {string.Join(", ", invalidCategoryIds)}");
            }

            var userCategories = validCategoryIds
                .Distinct()
                .Select(id => new UserCategory
                {
                    UserId = dto.UserId,
                    CategoryId = id
                });

            await context.UserCategories.AddRangeAsync(userCategories);
            await context.SaveChangesAsync();

            return Ok("User favorite categories saved successfully.");
        }

        #endregion
    }
}
