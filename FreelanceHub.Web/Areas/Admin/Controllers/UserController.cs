using FreelanceHub.Services.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceHub.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllUsersAsync();

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddManager(string id)
        {
            bool result = await _userService.AddManagerAsync(id);

            if (!result)
            {
                return BadRequest();
            }

            TempData["Success"] = "Manager role added.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveManager(string id)
        {
            bool result = await _userService.RemoveManagerAsync(id);

            if (!result)
            {
                return BadRequest();
            }

            TempData["Success"] = "Manager role removed.";

            return RedirectToAction(nameof(Index));
        }
    }
}