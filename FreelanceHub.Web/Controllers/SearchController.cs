using FreelanceHub.Services.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceHub.Web.Controllers
{
    public class SearchController : Controller
    {
        private readonly IProjectService _projectService;

        public SearchController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        public async Task<IActionResult> Index(string? search, int? categoryId, int pageNumber = 1)
        {
            if (User.IsInRole("Administrator"))
            {
                return NotFound();
            }

            var model = await _projectService.GetOpenProjectsAsync(search, categoryId, pageNumber);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            if (User.IsInRole("Administrator"))
            {
                return NotFound();
            }

            var project = await _projectService.GetOpenProjectDetailsAsync(id);

            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }
    }
}