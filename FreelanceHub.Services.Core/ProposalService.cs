using FreelanceHub.Common.Enums;
using FreelanceHub.Data.Models;
using FreelanceHub.Data.Repository.Contracts;
using FreelanceHub.Services.Core.Interfaces;
using FreelanceHub.Web.ViewModels.Proposal;
using Microsoft.EntityFrameworkCore;

namespace FreelanceHub.Services.Core
{
    public class ProposalService : IProposalService
    {
        private readonly IRepository<Proposal> _proposalRepository;
        private readonly IRepository<Project> _projectRepository;

        public ProposalService(
            IRepository<Proposal> proposalRepository,
            IRepository<Project> projectRepository)
        {
            _proposalRepository = proposalRepository;
            _projectRepository = projectRepository;
        }

        public async Task<bool> CreateAsync(
            Guid projectId,
            ProposalFormViewModel model,
            string freelancerId)
        {
            var project = await _projectRepository.GetAllAttached()
                .FirstOrDefaultAsync(p => p.Id == projectId && !p.IsDeleted);

            if (project == null)
            {
                return false;
            }

            if (project.Status != ProjectStatus.Open)
            {
                return false;
            }
            if (project.ClientId == freelancerId ||
                project.Deadline.Date < DateTime.Today)
            {
                return false;
            }
            if (model.Price < 1 || model.Price > 1000000)
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(model.Message) ||
                model.Message.Trim().Length < 10 ||
                model.Message.Length > 2000)
            {
                return false;
            }

            bool exists = await _proposalRepository.GetAllAttached()
                .AnyAsync(p => p.ProjectId == projectId && p.FreelancerId == freelancerId);

            if (exists)
            {
                return false;
            }

            var proposal = new Proposal
            {
                Id = Guid.NewGuid(),
                ProjectId = projectId,
                FreelancerId = freelancerId,
                Message = model.Message.Trim(),
                Price = model.Price,
                CreatedOn = DateTime.UtcNow,
                Status = ProposalStatus.Pending
            };

            await _proposalRepository.AddAsync(proposal);
            await _proposalRepository.SaveChangesAsync();

            return true;
        }
    }
}