using FreelanceHub.Common.Enums;

namespace FreelanceHub.Web.ViewModels.Project
{
    public class ProjectViewModel
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public decimal Budget { get; set; }

        public DateTime Deadline { get; set; }

        public ProjectStatus Status { get; set; }
    }
}