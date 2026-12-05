using FreelanceHub.Web.ViewModels.Review;

namespace FreelanceHub.Services.Core.Interfaces
{
    public interface IReviewService
    {
        Task<bool> CanReviewAsync(Guid projectId, string clientId);

        Task<bool> CreateAsync(Guid projectId, ReviewFormViewModel model, string clientId);
    }
}