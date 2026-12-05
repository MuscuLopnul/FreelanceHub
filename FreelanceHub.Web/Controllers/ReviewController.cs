using System.Security.Claims;
using FreelanceHub.Services.Core.Interfaces;
using FreelanceHub.Web.ViewModels.Review;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceHub.Web.Controllers
{
    [Authorize(Roles = "Client")]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly IProjectService _projectService;

        public ReviewController(IReviewService reviewService, IProjectService projectService)
        {
            _reviewService = reviewService;
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            var project = await _projectService.GetDetailsAsync(id, userId);

            if (project == null)
            {
                return NotFound();
            }

            if (!await _reviewService.CanReviewAsync(id, userId))
            {
                TempData["Error"] = "You cannot leave a review for this project.";

                return RedirectToAction("Details", "Project", new { id });
            }

            ViewData["ProjectId"] = id;
            ViewData["ProjectTitle"] = project.Title;

            return View(new ReviewFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Guid id, ReviewFormViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            var project = await _projectService.GetDetailsAsync(id, userId);

            if (project == null)
            {
                return NotFound();
            }

            if (!await _reviewService.CanReviewAsync(id, userId))
            {
                TempData["Error"] = "You cannot leave a review for this project.";

                return RedirectToAction("Details", "Project", new { id });
            }

            if (ModelState.IsValid)
            {
                bool result = await _reviewService.CreateAsync(id, model, userId);

                if (result)
                {
                    TempData["Success"] = "Thank you! Your review was submitted.";

                    return RedirectToAction("Details", "Project", new { id });
                }

                ModelState.AddModelError(string.Empty, "Could not submit review.");
            }

            ViewData["ProjectId"] = id;
            ViewData["ProjectTitle"] = project.Title;

            return View(model);
        }
    }
}