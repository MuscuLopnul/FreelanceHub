using FreelanceHub.Common.Enums;

namespace FreelanceHub.Web.ViewModels.Project
{
    public class ProjectDetailsViewModel
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public decimal Budget { get; set; }

        public string ClientId { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }

        public DateTime Deadline { get; set; }

        public ProjectStatus Status { get; set; }
    }
}