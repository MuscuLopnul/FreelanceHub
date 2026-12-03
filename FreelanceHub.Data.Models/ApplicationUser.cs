using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using static FreelanceHub.Common.EntityValidationConstants;

namespace FreelanceHub.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [MaxLength(FirstNameMaxLength)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(LastNameMaxLength)]
        public string LastName { get; set; } = string.Empty;

        public DateTime RegisteredOn { get; set; } = DateTime.UtcNow;
    }
}