using FreelanceHub.Web.ViewModels.Proposal;

namespace FreelanceHub.Services.Core.Interfaces
{
    public interface IProposalService
    {
        Task<bool> CreateAsync(
            Guid projectId,
            ProposalFormViewModel model,
            string freelancerId);
    }
}