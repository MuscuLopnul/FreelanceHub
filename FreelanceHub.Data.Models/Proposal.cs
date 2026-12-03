using System.ComponentModel.DataAnnotations;
using FreelanceHub.Common.Enums;

namespace FreelanceHub.Data.Models
{
    public class Proposal
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Message { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public ProposalStatus Status { get; set; }

        public Guid ProjectId { get; set; }

        public Project Project { get; set; } = null!;

        [Required]
        public string FreelancerId { get; set; } = string.Empty;

        public ApplicationUser Freelancer { get; set; } = null!;
    }
}