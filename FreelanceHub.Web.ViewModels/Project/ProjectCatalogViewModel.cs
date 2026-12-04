namespace FreelanceHub.Web.ViewModels.Project
{
    public class ProjectCatalogViewModel
    {
        public string? Search { get; set; }

        public int? CategoryId { get; set; }

        public int PageNumber { get; set; }

        public int TotalPages { get; set; }

        public IEnumerable<ProjectViewModel> Projects { get; set; }
            = new List<ProjectViewModel>();

        public IEnumerable<CategoryViewModel> Categories { get; set; }
            = new List<CategoryViewModel>();
    }
}