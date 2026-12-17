using Microsoft.AspNetCore.Mvc;

namespace GoodHabitsTracker.Web.Controllers
{
    public class ErrorController : Controller
    {
        [Route("Error/{statusCode}")]
        public IActionResult HttpStatusCodeHandler(int statusCode)
        {
            Response.StatusCode = statusCode;

            return statusCode switch
            {
                404 => View("NotFound"),
                500 => View("ServerError"),
                _ => View("ServerError")
            };
        }

        [Route("Error")]
        public IActionResult Error()
        {
            Response.StatusCode = 500;
            return View("ServerError");
        }
    }
}
