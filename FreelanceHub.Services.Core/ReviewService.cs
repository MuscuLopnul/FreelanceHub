using FreelanceHub.Common.Enums;
using FreelanceHub.Data.Models;
using FreelanceHub.Data.Repository.Contracts;
using FreelanceHub.Services.Core.Interfaces;
using FreelanceHub.Web.ViewModels.Review;
using Microsoft.EntityFrameworkCore;

namespace FreelanceHub.Services.Core
{
    public class ReviewService : IReviewService
    {
        private readonly IRepository<Review> _reviewRepository;
        private readonly IRepository<Project> _projectRepository;

        public ReviewService(IRepository<Review> reviewRepository, IRepository<Project> projectRepository)
        {
            _reviewRepository = reviewRepository;
            _projectRepository = projectRepository;
        }

        public async Task<bool> CanReviewAsync(Guid projectId, string clientId)
        {
            var project = await _projectRepository.GetAllAttached()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == projectId && p.ClientId == clientId && !p.IsDeleted);

            if (project == null)
            {
                return false;
            }

            if (project.Status != ProjectStatus.Completed || project.FreelancerId == null)
            {
                return false;
            }

            bool reviewExists = await _reviewRepository.GetAllAttached()
                .AnyAsync(r => r.ProjectId == projectId);

            return !reviewExists;
        }

        public async Task<bool> CreateAsync(Guid projectId, ReviewFormViewModel model, string clientId)
        {
            if (model.Rating < 1 || model.Rating > 5)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(model.Comment) || model.Comment.Trim().Length < 5 || model.Comment.Length > 1000)
            {
                return false;
            }

            if (!await CanReviewAsync(projectId, clientId))
            {
                return false;
            }

            var project = await _projectRepository.GetAllAttached()
                .FirstAsync(p => p.Id == projectId);

            var review = new Review
            {
                Id = Guid.NewGuid(),
                Rating = model.Rating,
                Comment = model.Comment.Trim(),
                CreatedOn = DateTime.UtcNow,
                ProjectId = projectId,
                ClientId = clientId,
                FreelancerId = project.FreelancerId!
            };

            await _reviewRepository.AddAsync(review);
            await _reviewRepository.SaveChangesAsync();

            return true;
        }
    }
}