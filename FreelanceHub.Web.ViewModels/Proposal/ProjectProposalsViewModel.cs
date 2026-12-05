using FreelanceHub.Common.Enums;

namespace FreelanceHub.Web.ViewModels.Proposal
{
    public class ProjectProposalsViewModel
    {
        public Guid ProjectId { get; set; }

        public string ProjectTitle { get; set; } = string.Empty;

        public ProjectStatus Status { get; set; }

        public IEnumerable<ProposalViewModel> Proposals { get; set; } = new List<ProposalViewModel>();
    }
}