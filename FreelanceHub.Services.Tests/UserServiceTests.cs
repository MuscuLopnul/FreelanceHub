using FreelanceHub.Data.Models;
using FreelanceHub.Services.Core;
using Microsoft.AspNetCore.Identity;
using Moq;
using NUnit.Framework;

namespace FreelanceHub.Services.Tests
{
    [TestFixture]
    public class UserServiceTests
    {
        private Mock<UserManager<ApplicationUser>> _userManager = null!;
        private UserService _service = null!;
        private ApplicationUser _user = null!;

        [SetUp]
        public void SetUp()
        {
            var store = new Mock<IUserStore<ApplicationUser>>();

            _userManager = new Mock<UserManager<ApplicationUser>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _service = new UserService(_userManager.Object);

            _user = new ApplicationUser { Id = "user-1", UserName = "user1" };

            _userManager.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(_user);
        }

        [Test]
        public async Task AddManagerAsync_UnknownUser_ReturnsFalse()
        {
            var result = await _service.AddManagerAsync("missing-user");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task AddManagerAsync_NormalUser_AddsManagerRole()
        {
            _userManager.Setup(m => m.AddToRoleAsync(_user, "Manager")).ReturnsAsync(IdentityResult.Success);

            var result = await _service.AddManagerAsync("user-1");

            Assert.That(result, Is.True);
            _userManager.Verify(m => m.AddToRoleAsync(_user, "Manager"), Times.Once);
        }

        [Test]
        public async Task AddManagerAsync_Administrator_ReturnsFalse()
        {
            _userManager.Setup(m => m.IsInRoleAsync(_user, "Administrator")).ReturnsAsync(true);

            var result = await _service.AddManagerAsync("user-1");

            Assert.That(result, Is.False);
            _userManager.Verify(m => m.AddToRoleAsync(_user, "Manager"), Times.Never);
        }

        [Test]
        public async Task AddManagerAsync_AlreadyManager_ReturnsFalse()
        {
            _userManager.Setup(m => m.IsInRoleAsync(_user, "Manager")).ReturnsAsync(true);

            var result = await _service.AddManagerAsync("user-1");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task RemoveManagerAsync_Manager_RemovesManagerRole()
        {
            _userManager.Setup(m => m.IsInRoleAsync(_user, "Manager")).ReturnsAsync(true);
            _userManager.Setup(m => m.RemoveFromRoleAsync(_user, "Manager")).ReturnsAsync(IdentityResult.Success);

            var result = await _service.RemoveManagerAsync("user-1");

            Assert.That(result, Is.True);
            _userManager.Verify(m => m.RemoveFromRoleAsync(_user, "Manager"), Times.Once);
        }

        [Test]
        public async Task RemoveManagerAsync_NotManager_ReturnsFalse()
        {
            var result = await _service.RemoveManagerAsync("user-1");

            Assert.That(result, Is.False);
        }
    }
}