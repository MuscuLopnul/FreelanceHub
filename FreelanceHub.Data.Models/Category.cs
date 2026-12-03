using System.ComponentModel.DataAnnotations;
using static FreelanceHub.Common.EntityValidationConstants;

namespace FreelanceHub.Data.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(CategoryNameMaxLength)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Project> Projects { get; set; }
            = new List<Project>();
    }
}