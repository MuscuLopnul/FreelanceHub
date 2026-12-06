using FreelanceHub.Common.Enums;
using FreelanceHub.Data.Models;
using FreelanceHub.Data.Repository.Contracts;
using FreelanceHub.Services.Core.Interfaces;
using FreelanceHub.Web.ViewModels.Project;
using Microsoft.EntityFrameworkCore;

namespace FreelanceHub.Services.Core
{
    public class ProjectService : IProjectService
    {
        private readonly IRepository<Project> _projectRepository;
        private readonly IRepository<Category> _categoryRepository;

        public ProjectService(
            IRepository<Project> projectRepository,
            IRepository<Category> categoryRepository)
        {
            _projectRepository = projectRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryViewModel>> GetCategoriesAsync()
        {
            return await _categoryRepository.GetAllAttached()
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategoryViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();
        }

        public async Task<bool> CreateAsync(
            ProjectFormViewModel model, string clientId)
        {
            if (string.IsNullOrWhiteSpace(clientId))
                return false;

            if (!model.Deadline.HasValue ||
                model.Deadline.Value.Date <= DateTime.Today)
                return false;

            if (model.Budget < 1 || model.Budget > 1000000)
                return false;

            bool categoryExists = await _categoryRepository
                .GetAllAttached()
                .AnyAsync(c => c.Id == model.CategoryId);

            if (!categoryExists)
                return false;

            var project = new Project
            {
                Id = Guid.NewGuid(),
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                Budget = model.Budget,
                Deadline = model.Deadline.Value.Date,
                CreatedOn = DateTime.UtcNow,
                CategoryId = model.CategoryId,
                ClientId = clientId,
                Status = ProjectStatus.Pending,
                IsDeleted = false
            };

            await _projectRepository.AddAsync(project);
            await _projectRepository.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ProjectViewModel>> GetMyProjectsAsync(
            string clientId)
        {
            return await _projectRepository.GetAllAttached()
                .AsNoTracking()
                .Where(p => p.ClientId == clientId && !p.IsDeleted)
                .OrderByDescending(p => p.CreatedOn)
                .Select(p => new ProjectViewModel
                {
                    Id = p.Id,
                    Title = p.Title,
                    Category = p.Category.Name,
                    Budget = p.Budget,
                    Deadline = p.Deadline,
                    Status = p.Status
                })
                .ToListAsync();


        }

        public async Task<ProjectDetailsViewModel?> GetDetailsAsync(
          Guid id, string clientId)
        {
            return await _projectRepository.GetAllAttached()
                .AsNoTracking()
                .Where(p => p.Id == id &&
                            p.ClientId == clientId &&
                            !p.IsDeleted)
                .Select(p => new ProjectDetailsViewModel
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Category = p.Category.Name,
                    Budget = p.Budget,
                    CreatedOn = p.CreatedOn,
                    Deadline = p.Deadline,
                    Status = p.Status
                })
                .FirstOrDefaultAsync();
        }
        public async Task<bool> DeleteAsync(Guid id, string clientId)
        {
            var project = await _projectRepository.GetAllAttached()
                .FirstOrDefaultAsync(p =>
                    p.Id == id &&
                    p.ClientId == clientId &&
                    !p.IsDeleted);

            if (project == null)
                return false;

            if (project.Status != ProjectStatus.Pending &&
                project.Status != ProjectStatus.Rejected)
                return false;

            project.IsDeleted = true;

            await _projectRepository.SaveChangesAsync();

            return true;
        }
        public async Task<ProjectCatalogViewModel> GetOpenProjectsAsync(
         string? search, int? categoryId, int pageNumber)
        {
            int pageSize = 6;

            var query = _projectRepository.GetAllAttached()
                .AsNoTracking()
                .Where(p => !p.IsDeleted && p.Status == ProjectStatus.Open);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Title.Contains(search));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            int totalProjects = await query.CountAsync();

            int totalPages = (int)Math.Ceiling(totalProjects / (double)pageSize);

            if (totalPages == 0)
            {
                totalPages = 1;
            }

            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            if (pageNumber > totalPages)
            {
                pageNumber = totalPages;
            }

            var projects = await query
                .OrderByDescending(p => p.CreatedOn)
                .ThenBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProjectViewModel
                {
                    Id = p.Id,
                    Title = p.Title,
                    Category = p.Category.Name,
                    Budget = p.Budget,
                    Deadline = p.Deadline,
                    Status = p.Status
                })
                .ToListAsync();

            return new ProjectCatalogViewModel
            {
                Search = search,
                CategoryId = categoryId,
                PageNumber = pageNumber,
                TotalPages = totalPages,
                Projects = projects,
                Categories = await GetCategoriesAsync()
            };
        }
        public async Task<IEnumerable<ProjectDetailsViewModel>> GetPendingProjectsAsync()
        {
            return await _projectRepository.GetAllAttached()
                .AsNoTracking()
                .Where(p => p.Status == ProjectStatus.Pending && !p.IsDeleted)
                .OrderBy(p => p.CreatedOn)
                .Select(p => new ProjectDetailsViewModel
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Category = p.Category.Name,
                    Budget = p.Budget,
                    CreatedOn = p.CreatedOn,
                    Deadline = p.Deadline,
                    Status = p.Status
                })
                .ToListAsync();
        }

        public async Task<bool> ChangeStatusAsync(Guid id, ProjectStatus status)
        {
            if (status != ProjectStatus.Open &&
                status != ProjectStatus.Rejected)
            {
                return false;
            }

            var project = await _projectRepository.GetAllAttached()
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (project == null)
            {
                return false;
            }

            if (project.Status != ProjectStatus.Pending)
            {
                return false;
            }

            project.Status = status;

            await _projectRepository.SaveChangesAsync();

            return true;
        }

        public async Task<ProjectFormViewModel?> GetForEditAsync(Guid id, string clientId)
        {
            var project = await _projectRepository.GetAllAttached()
                .FirstOrDefaultAsync(p => p.Id == id && p.ClientId == clientId && !p.IsDeleted);

            if (project == null)
            {
                return null;
            }

            if (project.Status != ProjectStatus.Pending &&
                project.Status != ProjectStatus.Rejected)
            {
                return null;
            }

            return new ProjectFormViewModel
            {
                Title = project.Title,
                Description = project.Description,
                Budget = project.Budget,
                Deadline = project.Deadline,
                CategoryId = project.CategoryId,
                Categories = await GetCategoriesAsync()
            };
        }

        public async Task<bool> EditAsync(
            Guid id, ProjectFormViewModel model, string clientId)
        {
            var project = await _projectRepository.GetAllAttached()
                .FirstOrDefaultAsync(p => p.Id == id && p.ClientId == clientId && !p.IsDeleted);

            if (project == null)
            {
                return false;
            }

            if (project.Status != ProjectStatus.Pending &&
                project.Status != ProjectStatus.Rejected)
            {
                return false;
            }

            if (!model.Deadline.HasValue || model.Deadline.Value.Date <= DateTime.Today)
            {
                return false;
            }

            if (model.Budget < 1 || model.Budget > 1000000)
            {
                return false;
            }

            bool categoryExists = await _categoryRepository.GetAllAttached()
                .AnyAsync(c => c.Id == model.CategoryId);

            if (!categoryExists)
            {
                return false;
            }

            project.Title = model.Title.Trim();
            project.Description = model.Description.Trim();
            project.Budget = model.Budget;
            project.Deadline = model.Deadline.Value.Date;
            project.CategoryId = model.CategoryId;
            project.Status = ProjectStatus.Pending;

            await _projectRepository.SaveChangesAsync();

            return true;
        }
        public async Task<ProjectDetailsViewModel?> GetOpenProjectDetailsAsync(Guid id)
        {
            return await _projectRepository.GetAllAttached()
                .AsNoTracking()
                .Where(p => p.Id == id && p.Status == ProjectStatus.Open && !p.IsDeleted)
                .Select(p => new ProjectDetailsViewModel
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Category = p.Category.Name,
                    Budget = p.Budget,
                    CreatedOn = p.CreatedOn,
                    Deadline = p.Deadline,
                    Status = p.Status,
                    ClientId = p.ClientId.ToString()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> CompleteAsync(Guid id, string clientId)
        {
            var project = await _projectRepository.GetAllAttached()
                .FirstOrDefaultAsync(p => p.Id == id && p.ClientId == clientId && !p.IsDeleted);

            if (project == null)
            {
                return false;
            }

            if (project.Status != ProjectStatus.InProgress)
            {
                return false;
            }

            project.Status = ProjectStatus.Completed;

            await _projectRepository.SaveChangesAsync();

            return true;
        }
    }
}