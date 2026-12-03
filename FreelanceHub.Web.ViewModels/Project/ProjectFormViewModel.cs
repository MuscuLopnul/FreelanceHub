using System.ComponentModel.DataAnnotations;
using static FreelanceHub.Common.EntityValidationConstants;

namespace FreelanceHub.Web.ViewModels.Project
{
    public class ProjectFormViewModel
    {
        [Required]
        [StringLength(ProjectTitleMaxLength,
            MinimumLength = ProjectTitleMinLength)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(ProjectDescriptionMaxLength,
            MinimumLength = ProjectDescriptionMinLength)]
        public string Description { get; set; } = string.Empty;

        [Range(typeof(decimal), "1", "1000000")]
        public decimal Budget { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime? Deadline { get; set; }

        [Range(1, int.MaxValue)]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public IEnumerable<CategoryViewModel> Categories { get; set; }
            = new List<CategoryViewModel>();
    }
}