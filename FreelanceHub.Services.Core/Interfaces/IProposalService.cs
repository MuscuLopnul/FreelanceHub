using FreelanceHub.Web.ViewModels.Proposal;

namespace FreelanceHub.Services.Core.Interfaces
{
    public interface IProposalService
    {
        Task<bool> CreateAsync(
            Guid projectId,
            ProposalFormViewModel model,
            string freelancerId);

        Task<bool> HasProposalAsync(Guid projectId, string freelancerId);

        Task<ProjectProposalsViewModel?> GetForProjectAsync(
            Guid projectId, string clientId);

        Task<bool> AcceptAsync(Guid proposalId, string clientId);

        Task<bool> RejectAsync(Guid proposalId, string clientId);

        Task<IEnumerable<MyProposalViewModel>> GetMyProposalsAsync(string freelancerId);

        Task<MyProposalDetailsViewModel?> GetMyProposalDetailsAsync(Guid proposalId, string freelancerId);
    }
}