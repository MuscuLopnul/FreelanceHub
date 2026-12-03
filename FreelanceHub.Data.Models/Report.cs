using System.ComponentModel.DataAnnotations;

namespace FreelanceHub.Data.Models
{
    public class Report
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public bool IsResolved { get; set; }

        public Guid ProjectId { get; set; }

        public Project Project { get; set; } = null!;

        [Required]
        public string ReporterId { get; set; } = string.Empty;

        public ApplicationUser Reporter { get; set; } = null!;
    }
}