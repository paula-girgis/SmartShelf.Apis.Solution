using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartShelf.Apis.Errors;

namespace SmartShelf.Apis.Controllers
{
    [Route("Redirect/{code}")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)]//bec route must be api/controller/code ,,but we change it
    public class ErrorRedirectionController : ControllerBase
    {
        public ActionResult error(int code)
        {
            return NotFound(new ApiErrorResponse(code));
        }
    }
}
