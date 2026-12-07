using FreelanceHub.Data.Models;
using FreelanceHub.Data.Repository.Contracts;
using FreelanceHub.Services.Core.Interfaces;
using FreelanceHub.Web.ViewModels.Profile;
using Microsoft.EntityFrameworkCore;

namespace FreelanceHub.Services.Core
{
    public class ProfileService : IProfileService
    {
        private readonly IRepository<FreelancerProfile> _profileRepository;

        public ProfileService(IRepository<FreelancerProfile> profileRepository)
        {
            _profileRepository = profileRepository;
        }

        public async Task<ProfileFormViewModel?> GetMyProfileAsync(string userId)
        {
            return await _profileRepository.GetAllAttached()
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .Select(p => new ProfileFormViewModel
                {
                    Profession = p.Profession,
                    Description = p.Description,
                    Skills = p.Skills,
                    PortfolioUrl = p.PortfolioUrl,
                    HourlyRate = p.HourlyRate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> SaveAsync(string userId, ProfileFormViewModel model)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(model.Profession) || model.Profession.Trim().Length < 3)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(model.Description) || model.Description.Trim().Length < 20)
            {
                return false;
            }

            if (model.HourlyRate < 0 || model.HourlyRate > 1000)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(model.PortfolioUrl) && !model.PortfolioUrl.StartsWith("http://") && !model.PortfolioUrl.StartsWith("https://"))
            {
                return false;
            }

            var profile = await _profileRepository.GetAllAttached()
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                profile = new FreelancerProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = userId
                };

                await _profileRepository.AddAsync(profile);
            }

            profile.Profession = model.Profession.Trim();
            profile.Description = model.Description.Trim();
            profile.Skills = string.IsNullOrWhiteSpace(model.Skills) ? null : model.Skills.Trim();
            profile.PortfolioUrl = string.IsNullOrWhiteSpace(model.PortfolioUrl) ? null : model.PortfolioUrl.Trim();
            profile.HourlyRate = model.HourlyRate;

            await _profileRepository.SaveChangesAsync();

            return true;
        }

        public async Task<ProfileViewModel?> GetByUserIdAsync(string userId)
        {
            return await _profileRepository.GetAllAttached()
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .Select(p => new ProfileViewModel
                {
                    FreelancerName = p.User.FirstName + " " + p.User.LastName,
                    Profession = p.Profession,
                    Description = p.Description,
                    Skills = p.Skills,
                    PortfolioUrl = p.PortfolioUrl,
                    HourlyRate = p.HourlyRate
                })
                .FirstOrDefaultAsync();
        }
    }
}