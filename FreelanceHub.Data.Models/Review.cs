using System.ComponentModel.DataAnnotations;

namespace FreelanceHub.Data.Models
{
    public class Review
    {
        [Key]
        public Guid Id { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public Guid ProjectId { get; set; }

        public Project Project { get; set; } = null!;

        [Required]
        public string ClientId { get; set; } = string.Empty;

        public ApplicationUser Client { get; set; } = null!;

        [Required]
        public string FreelancerId { get; set; } = string.Empty;

        public ApplicationUser Freelancer { get; set; } = null!;
    }
}