using FreelanceHub.Web.ViewModels.Profile;

namespace FreelanceHub.Services.Core.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileFormViewModel?> GetMyProfileAsync(string userId);

        Task<bool> SaveAsync(string userId, ProfileFormViewModel model);

        Task<ProfileViewModel?> GetByUserIdAsync(string userId);
    }
}