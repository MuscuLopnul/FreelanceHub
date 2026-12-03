using System.ComponentModel.DataAnnotations;

namespace FreelanceHub.Data.Models
{
    public class FreelancerProfile
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Profession { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Skills { get; set; }

        [MaxLength(500)]
        public string? PortfolioUrl { get; set; }

        public decimal HourlyRate { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser User { get; set; } = null!;
    }
}