using Microsoft.AspNetCore.Mvc;

namespace FreelanceHub.Web.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Index(int id)
        {
            Response.StatusCode = id;

            if (id == 404)
            {
                return View("NotFound");
            }

            if (id == 500)
            {
                return View("ServerError");
            }

            return View("Index", id);
        }
    }
}