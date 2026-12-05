using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SmartShelf.Apis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ApiBaseController : ControllerBase
    {
        protected bool IsCurrentUser(string? userId) =>
            userId is not null && userId == User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}
