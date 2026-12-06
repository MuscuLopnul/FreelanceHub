using FreelanceHub.Common.Enums;

namespace FreelanceHub.Web.ViewModels.Proposal
{
    public class MyProposalDetailsViewModel
    {
        public Guid Id { get; set; }

        public string Message { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public DateTime CreatedOn { get; set; }

        public ProposalStatus Status { get; set; }

        public Guid ProjectId { get; set; }

        public string ProjectTitle { get; set; } = string.Empty;

        public string ProjectDescription { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public decimal Budget { get; set; }

        public DateTime Deadline { get; set; }

        public ProjectStatus ProjectStatus { get; set; }

        public string ClientName { get; set; } = string.Empty;
    }
}