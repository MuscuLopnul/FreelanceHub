using FreelanceHub.Data.Models;
using FreelanceHub.Services.Core.Interfaces;
using FreelanceHub.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FreelanceHub.Services.Core
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IEnumerable<UserViewModel>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();

            var result = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                result.Add(new UserViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email ?? string.Empty,
                    Roles = roles
                });
            }

            return result;
        }

        public async Task<bool> AddManagerAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return false;
            }

            if (await _userManager.IsInRoleAsync(user, "Administrator"))
            {
                return false;
            }

            if (await _userManager.IsInRoleAsync(user, "Manager"))
            {
                return false;
            }

            var result = await _userManager.AddToRoleAsync(user, "Manager");

            return result.Succeeded;
        }

        public async Task<bool> RemoveManagerAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return false;
            }

            if (await _userManager.IsInRoleAsync(user, "Administrator"))
            {
                return false;
            }

            if (!await _userManager.IsInRoleAsync(user, "Manager"))
            {
                return false;
            }

            var result = await _userManager.RemoveFromRoleAsync(user, "Manager");

            return result.Succeeded;
        }
    }
}