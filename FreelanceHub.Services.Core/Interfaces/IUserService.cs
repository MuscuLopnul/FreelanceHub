using FreelanceHub.Web.ViewModels.Admin;

namespace FreelanceHub.Services.Core.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserViewModel>> GetAllUsersAsync();

        Task<bool> AddManagerAsync(string id);

        Task<bool> RemoveManagerAsync(string id);
    }
}