using System.Security.Claims;
using FreelanceHub.Services.Core.Interfaces;
using FreelanceHub.Web.ViewModels.Proposal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelanceHub.Web.Controllers
{
    [Authorize]
    public class ProposalController : Controller
    {
        private readonly IProposalService _proposalService;
        private readonly IProjectService _projectService;

        public ProposalController(IProposalService proposalService, IProjectService projectService)
        {
            _proposalService = proposalService;
            _projectService = projectService;
        }

        [HttpGet]
        [Authorize(Roles = "Freelancer")]
        public async Task<IActionResult> Create(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            var project = await _projectService.GetOpenProjectDetailsAsync(id);

            if (project == null || project.Deadline.Date < DateTime.Today)
            {
                return NotFound();
            }

            if (await _proposalService.HasProposalAsync(id, userId))
            {
                TempData["Error"] = "You have already sent a proposal for this project.";

                return RedirectToAction("Details", "Search", new { id });
            }

            ViewData["ProjectId"] = id;
            ViewData["ProjectTitle"] = project.Title;

            return View(new ProposalFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Freelancer")]
        public async Task<IActionResult> Create(Guid id, ProposalFormViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            var project = await _projectService.GetOpenProjectDetailsAsync(id);

            if (project == null || project.Deadline.Date < DateTime.Today)
            {
                return NotFound();
            }

            if (await _proposalService.HasProposalAsync(id, userId))
            {
                TempData["Error"] = "You have already sent a proposal for this project.";

                return RedirectToAction("Details", "Search", new { id });
            }

            if (ModelState.IsValid)
            {
                bool result = await _proposalService.CreateAsync(id, model, userId);

                if (result)
                {
                    TempData["Success"] = "Proposal sent successfully.";

                    return RedirectToAction("Details", "Search", new { id });
                }

                ModelState.AddModelError(string.Empty, "Could not send proposal.");
            }

            ViewData["ProjectId"] = id;
            ViewData["ProjectTitle"] = project.Title;

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Freelancer")]
        public async Task<IActionResult> Mine()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            var proposals = await _proposalService.GetMyProposalsAsync(userId);

            return View(proposals);
        }

        [HttpGet]
        [Authorize(Roles = "Freelancer")]
        public async Task<IActionResult> Details(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            var model = await _proposalService.GetMyProposalDetailsAsync(id, userId);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> ForProject(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            var model = await _proposalService.GetForProjectAsync(id, userId);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> Accept(Guid id, Guid projectId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            bool result = await _proposalService.AcceptAsync(id, userId);

            if (result)
            {
                TempData["Success"] = "Proposal accepted. The project is now in progress.";
            }
            else
            {
                TempData["Error"] = "Could not accept this proposal.";
            }

            return RedirectToAction(nameof(ForProject), new { id = projectId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> Reject(Guid id, Guid projectId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            bool result = await _proposalService.RejectAsync(id, userId);

            if (result)
            {
                TempData["Success"] = "Proposal rejected.";
            }
            else
            {
                TempData["Error"] = "Could not reject this proposal.";
            }

            return RedirectToAction(nameof(ForProject), new { id = projectId });
        }
    }
}