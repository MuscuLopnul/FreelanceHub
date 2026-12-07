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

            bool exists = await HasProposalAsync(projectId, freelancerId);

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

        public async Task<bool> HasProposalAsync(
            Guid projectId, string freelancerId)
        {
            return await _proposalRepository.GetAllAttached()
                .AnyAsync(p => p.ProjectId == projectId && p.FreelancerId == freelancerId);
        }

        public async Task<ProjectProposalsViewModel?> GetForProjectAsync(
            Guid projectId, string clientId)
        {
            var project = await _projectRepository.GetAllAttached()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == projectId && p.ClientId == clientId && !p.IsDeleted);

            if (project == null)
            {
                return null;
            }

            var proposals = await _proposalRepository.GetAllAttached()
                .AsNoTracking()
                .Where(p => p.ProjectId == projectId)
                .OrderByDescending(p => p.CreatedOn)
                .Select(p => new ProposalViewModel
                {
                    Id = p.Id,
                    FreelancerId = p.FreelancerId,
                    FreelancerName = p.Freelancer.FirstName + " " + p.Freelancer.LastName,
                    Message = p.Message,
                    Price = p.Price,
                    CreatedOn = p.CreatedOn,
                    Status = p.Status
                })
                .ToListAsync();

            return new ProjectProposalsViewModel
            {
                ProjectId = project.Id,
                ProjectTitle = project.Title,
                Status = project.Status,
                Proposals = proposals
            };
        }

        public async Task<bool> AcceptAsync(Guid proposalId, string clientId)
        {
            var proposal = await _proposalRepository.GetAllAttached()
                .Include(p => p.Project)
                .FirstOrDefaultAsync(p => p.Id == proposalId);

            if (proposal == null)
            {
                return false;
            }

            var project = proposal.Project;

            if (project.ClientId != clientId || project.IsDeleted)
            {
                return false;
            }

            if (project.Status != ProjectStatus.Open)
            {
                return false;
            }

            if (proposal.Status != ProposalStatus.Pending)
            {
                return false;
            }

            var otherProposals = await _proposalRepository.GetAllAttached()
                .Where(p => p.ProjectId == project.Id &&
                            p.Id != proposal.Id &&
                            p.Status == ProposalStatus.Pending)
                .ToListAsync();

            foreach (var other in otherProposals)
            {
                other.Status = ProposalStatus.Rejected;
            }

            proposal.Status = ProposalStatus.Accepted;
            project.FreelancerId = proposal.FreelancerId;
            project.Status = ProjectStatus.InProgress;

            await _proposalRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RejectAsync(Guid proposalId, string clientId)
        {
            var proposal = await _proposalRepository.GetAllAttached()
                .Include(p => p.Project)
                .FirstOrDefaultAsync(p => p.Id == proposalId);

            if (proposal == null)
            {
                return false;
            }

            if (proposal.Project.ClientId != clientId ||
                proposal.Project.IsDeleted)
            {
                return false;
            }

            if (proposal.Project.Status != ProjectStatus.Open)
            {
                return false;
            }

            if (proposal.Status != ProposalStatus.Pending)
            {
                return false;
            }

            proposal.Status = ProposalStatus.Rejected;

            await _proposalRepository.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<MyProposalViewModel>> GetMyProposalsAsync(string freelancerId)
        {
            return await _proposalRepository.GetAllAttached()
                .AsNoTracking()
                .Where(p => p.FreelancerId == freelancerId && !p.Project.IsDeleted)
                .OrderByDescending(p => p.CreatedOn)
                .Select(p => new MyProposalViewModel
                {
                    Id = p.Id,
                    ProjectId = p.ProjectId,
                    ProjectTitle = p.Project.Title,
                    Price = p.Price,
                    CreatedOn = p.CreatedOn,
                    Status = p.Status,
                    ProjectStatus = p.Project.Status
                })
                .ToListAsync();
        }

        public async Task<MyProposalDetailsViewModel?> GetMyProposalDetailsAsync(Guid proposalId, string freelancerId)
        {
            return await _proposalRepository.GetAllAttached()
                .AsNoTracking()
                .Where(p => p.Id == proposalId && p.FreelancerId == freelancerId && !p.Project.IsDeleted)
                .Select(p => new MyProposalDetailsViewModel
                {
                    Id = p.Id,
                    Message = p.Message,
                    Price = p.Price,
                    CreatedOn = p.CreatedOn,
                    Status = p.Status,
                    ProjectId = p.ProjectId,
                    ProjectTitle = p.Project.Title,
                    ProjectDescription = p.Project.Description,
                    Category = p.Project.Category.Name,
                    Budget = p.Project.Budget,
                    Deadline = p.Project.Deadline,
                    ProjectStatus = p.Project.Status,
                    ClientName = p.Project.Client.FirstName + " " + p.Project.Client.LastName
                })
                .FirstOrDefaultAsync();
        }
    }
}