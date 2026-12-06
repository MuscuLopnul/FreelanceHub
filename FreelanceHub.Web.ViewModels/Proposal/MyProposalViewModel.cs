using FreelanceHub.Common.Enums;

namespace FreelanceHub.Web.ViewModels.Proposal
{
    public class MyProposalViewModel
    {
        public Guid Id { get; set; }

        public Guid ProjectId { get; set; }

        public string ProjectTitle { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public DateTime CreatedOn { get; set; }

        public ProposalStatus Status { get; set; }

        public ProjectStatus ProjectStatus { get; set; }
    }
}