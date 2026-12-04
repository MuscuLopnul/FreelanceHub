using FreelanceHub.Common.Enums;
using FreelanceHub.Services.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceHub.Web.Areas.Manager.Controllers
{
    [Area("Manager")]
    [Authorize(Roles = "Manager,Administrator")]
    public class ProjectController : Controller
    {
        private readonly IProjectService _projectService;

        public ProjectController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        public async Task<IActionResult> Index()
        {
            var projects = await _projectService.GetPendingProjectsAsync();

            return View(projects);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(Guid id)
        {
            bool result = await _projectService.ChangeStatusAsync(
                id, ProjectStatus.Open);

            if (!result)
            {
                return BadRequest();
            }

            TempData["Success"] = "Project approved.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(Guid id)
        {
            bool result = await _projectService.ChangeStatusAsync(
                id, ProjectStatus.Rejected);

            if (!result)
            {
                return BadRequest();
            }

            TempData["Success"] = "Project rejected.";

            return RedirectToAction(nameof(Index));
        }
    }
}