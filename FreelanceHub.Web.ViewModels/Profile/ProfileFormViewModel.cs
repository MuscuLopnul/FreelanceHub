using System.ComponentModel.DataAnnotations;

namespace FreelanceHub.Web.ViewModels.Profile
{
    public class ProfileFormViewModel
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Profession { get; set; } = string.Empty;

        [Required]
        [StringLength(2000, MinimumLength = 20)]
        public string Description { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Skills { get; set; }

        [Url]
        [StringLength(500)]
        [Display(Name = "Portfolio link")]
        public string? PortfolioUrl { get; set; }

        [Range(typeof(decimal), "0", "1000")]
        [Display(Name = "Hourly rate")]
        public decimal HourlyRate { get; set; }
    }
}