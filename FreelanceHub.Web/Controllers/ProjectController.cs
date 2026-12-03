using System.Security.Claims;
using FreelanceHub.Services.Core.Interfaces;
using FreelanceHub.Web.ViewModels.Project;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceHub.Web.Controllers
{
    [Authorize(Roles = "Client")]
    public class ProjectController : Controller
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new ProjectFormViewModel
            {
                Categories = await _projectService.GetCategoriesAsync(),
                Deadline = DateTime.Today.AddDays(1)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ProjectFormViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Challenge();

            if (model.Deadline.HasValue &&
                model.Deadline.Value.Date <= DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(model.Deadline),
                    "Deadline must be in the future.");
            }

            if (!ModelState.IsValid)
            {
                model.Categories =
                    await _projectService.GetCategoriesAsync();

                return View(model);
            }

            bool result = await _projectService.CreateAsync(model, userId);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty, "Could not create project.");

                model.Categories =
                    await _projectService.GetCategoriesAsync();

                return View(model);
            }

            TempData["Success"] = "Project created successfully.";

            return RedirectToAction(nameof(MyProjects));
        }

        [HttpGet]
        public async Task<IActionResult> MyProjects()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Challenge();

            var projects = await _projectService
                .GetMyProjectsAsync(userId);

            return View(projects);
        }
    }
}