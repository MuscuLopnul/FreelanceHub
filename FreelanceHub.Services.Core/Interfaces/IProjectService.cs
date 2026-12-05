using FreelanceHub.Common.Enums;
using FreelanceHub.Web.ViewModels.Project;

namespace FreelanceHub.Services.Core.Interfaces
{
    public interface IProjectService
    {
        Task<IEnumerable<CategoryViewModel>> GetCategoriesAsync();

        Task<bool> CreateAsync(
            ProjectFormViewModel model, string clientId);

        Task<IEnumerable<ProjectViewModel>> GetMyProjectsAsync(
            string clientId);
        Task<ProjectDetailsViewModel?> GetDetailsAsync(
          Guid id, string clientId);

        Task<bool> DeleteAsync(Guid id, string clientId);
        Task<ProjectCatalogViewModel> GetOpenProjectsAsync(string? search, int? categoryId, int pageNumber);

        Task<IEnumerable<ProjectDetailsViewModel>> GetPendingProjectsAsync();
        Task<bool> ChangeStatusAsync(Guid id, ProjectStatus status);

        Task<ProjectFormViewModel?> GetForEditAsync(Guid id, string clientId);
        Task<bool> EditAsync(Guid id, ProjectFormViewModel model, string clientId);
        Task<ProjectDetailsViewModel?> GetOpenProjectDetailsAsync(Guid id);
        Task<bool> CompleteAsync(Guid id, string clientId);
    }
}