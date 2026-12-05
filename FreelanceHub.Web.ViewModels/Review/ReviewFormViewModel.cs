using System.ComponentModel.DataAnnotations;

namespace FreelanceHub.Web.ViewModels.Review
{
    public class ReviewFormViewModel
    {
        [Range(1, 5)]
        public int Rating { get; set; } = 5;

        [Required]
        [StringLength(1000, MinimumLength = 5)]
        public string Comment { get; set; } = string.Empty;
    }
}