namespace FreelanceHub.Data.Models
{
    public class SavedProject
    {
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser User { get; set; } = null!;

        public Guid ProjectId { get; set; }

        public Project Project { get; set; } = null!;
    }
}