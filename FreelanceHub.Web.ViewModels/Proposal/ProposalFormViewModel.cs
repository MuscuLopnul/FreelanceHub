using System.ComponentModel.DataAnnotations;

namespace FreelanceHub.Web.ViewModels.Proposal
{
    public class ProposalFormViewModel
    {
        [Required]
        [StringLength(2000, MinimumLength = 10)]
        public string Message { get; set; } = string.Empty;

        [Range(typeof(decimal), "1", "1000000")]
        public decimal Price { get; set; }
    }
}