using FreelanceHub.Common.Enums;

namespace FreelanceHub.Web.ViewModels.Proposal
{
    public class ProposalViewModel
    {
        public Guid Id { get; set; }

        public string FreelancerId { get; set; } = string.Empty;

        public string FreelancerName { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public DateTime CreatedOn { get; set; }

        public ProposalStatus Status { get; set; }
    }
}