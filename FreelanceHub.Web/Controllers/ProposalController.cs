using System.Security.Claims;
using FreelanceHub.Services.Core.Interfaces;
using FreelanceHub.Web.ViewModels.Proposal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceHub.Web.Controllers
{
    [Authorize(Roles = "Freelancer")]
    public class ProposalController : Controller
    {
        private readonly IProposalService _proposalService;
        private readonly IProjectService _projectService;

        public ProposalController(
            IProposalService proposalService,
            IProjectService projectService)
        {
            _proposalService = proposalService;
            _projectService = projectService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(Guid id)
        {
            var project = await _projectService
                .GetOpenProjectDetailsAsync(id);

            if (project == null || project.Deadline.Date < DateTime.Today)
            {
                return NotFound();
            }

            ViewData["ProjectId"] = id;
            ViewData["ProjectTitle"] = project.Title;

            return View(new ProposalFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Guid id, ProposalFormViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            var project = await _projectService
                .GetOpenProjectDetailsAsync(id);

            if (project == null ||
                project.Deadline.Date < DateTime.Today)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                bool result = await _proposalService
                    .CreateAsync(id, model, userId);

                if (result)
                {
                    TempData["Success"] = "Proposal sent successfully.";

                    return RedirectToAction(
                        "Details", "Browse", new { id });
                }

                ModelState.AddModelError(
                    string.Empty, "Could not send proposal.");
            }

            ViewData["ProjectId"] = id;
            ViewData["ProjectTitle"] = project.Title;

            return View(model);
        }
    }
}