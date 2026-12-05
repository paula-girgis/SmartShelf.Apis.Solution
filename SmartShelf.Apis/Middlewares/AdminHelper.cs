using Microsoft.AspNetCore.Identity;
using SmartShelf.Core.Entities;
using System.Threading.Tasks;

public class AdminHelper
{
    private readonly UserManager<User> _userManager;

    public AdminHelper(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> IsUserAdminAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user != null)
        {
            return user.IsAdmin;
        }
        return false;
    }
}
