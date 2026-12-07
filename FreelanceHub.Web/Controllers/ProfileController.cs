using System.Security.Claims;
using FreelanceHub.Services.Core.Interfaces;
using FreelanceHub.Web.ViewModels.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceHub.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        [HttpGet]
        [Authorize(Roles = "Freelancer")]
        public async Task<IActionResult> Edit()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            var model = await _profileService.GetMyProfileAsync(userId);

            return View(model ?? new ProfileFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Freelancer")]
        public async Task<IActionResult> Edit(ProfileFormViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool result = await _profileService.SaveAsync(userId, model);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Could not save the profile.");

                return View(model);
            }

            TempData["Success"] = "Profile saved.";

            return RedirectToAction(nameof(Edit));
        }

        [HttpGet]
        [Authorize(Roles = "Client,Freelancer")]
        public async Task<IActionResult> Details(string id)
        {
            var profile = await _profileService.GetByUserIdAsync(id);

            if (profile == null)
            {
                return NotFound();
            }

            return View(profile);
        }
    }
}