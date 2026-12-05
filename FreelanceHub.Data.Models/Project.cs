using System.ComponentModel.DataAnnotations;
using FreelanceHub.Common.Enums;
using static FreelanceHub.Common.EntityValidationConstants;

namespace FreelanceHub.Data.Models
{
    public class Project
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(ProjectTitleMaxLength)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(ProjectDescriptionMaxLength)]
        public string Description { get; set; } = string.Empty;

        public decimal Budget { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public DateTime Deadline { get; set; }

        public ProjectStatus Status { get; set; }

        public bool IsDeleted { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        [Required]
        public string ClientId { get; set; } = string.Empty;

        public ApplicationUser Client { get; set; } = null!;
       
        public string? FreelancerId { get; set; }

        public ApplicationUser? Freelancer { get; set; }
    }
}