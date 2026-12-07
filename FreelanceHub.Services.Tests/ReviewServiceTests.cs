using FreelanceHub.Common.Enums;
using FreelanceHub.Data;
using FreelanceHub.Data.Models;
using FreelanceHub.Data.Repository;
using FreelanceHub.Services.Core;
using FreelanceHub.Web.ViewModels.Review;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace FreelanceHub.Services.Tests
{
    [TestFixture]
    public class ReviewServiceTests
    {
        private ApplicationDbContext _context = null!;
        private ReviewService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestHelper.CreateContext();

            _service = new ReviewService(
                new BaseRepository<Review>(_context),
                new BaseRepository<Project>(_context));
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        private Project AddProject(ProjectStatus status, string? freelancerId)
        {
            var project = new Project
            {
                Id = Guid.NewGuid(),
                Title = "Test project",
                Description = "Test project description",
                Budget = 100,
                Deadline = DateTime.Today.AddDays(10),
                Status = status,
                CategoryId = 1,
                ClientId = "client-1",
                FreelancerId = freelancerId
            };

            _context.Projects.Add(project);
            _context.SaveChanges();

            return project;
        }

        private ReviewFormViewModel CreateModel()
        {
            return new ReviewFormViewModel
            {
                Rating = 5,
                Comment = "Great work, thank you"
            };
        }

        [Test]
        public async Task CanReviewAsync_CompletedProject_ReturnsTrue()
        {
            var project = AddProject(ProjectStatus.Completed, "freelancer-1");

            var result = await _service.CanReviewAsync(project.Id, "client-1");

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task CanReviewAsync_ProjectNotCompleted_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.InProgress, "freelancer-1");

            var result = await _service.CanReviewAsync(project.Id, "client-1");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task CanReviewAsync_OtherClient_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Completed, "freelancer-1");

            var result = await _service.CanReviewAsync(project.Id, "client-2");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task CanReviewAsync_NoFreelancer_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Completed, null);

            var result = await _service.CanReviewAsync(project.Id, "client-1");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task CreateAsync_ValidModel_SavesReview()
        {
            var project = AddProject(ProjectStatus.Completed, "freelancer-1");

            var result = await _service.CreateAsync(project.Id, CreateModel(), "client-1");

            var review = await _context.Reviews.SingleAsync();

            Assert.That(result, Is.True);
            Assert.That(review.FreelancerId, Is.EqualTo("freelancer-1"));
            Assert.That(review.Rating, Is.EqualTo(5));
        }

        [Test]
        public async Task CreateAsync_SecondReviewForSameProject_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Completed, "freelancer-1");

            await _service.CreateAsync(project.Id, CreateModel(), "client-1");
            var second = await _service.CreateAsync(project.Id, CreateModel(), "client-1");

            Assert.That(second, Is.False);
        }

        [Test]
        public async Task CreateAsync_InvalidRating_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Completed, "freelancer-1");
            var model = CreateModel();
            model.Rating = 6;

            var result = await _service.CreateAsync(project.Id, model, "client-1");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task CreateAsync_ShortComment_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Completed, "freelancer-1");
            var model = CreateModel();
            model.Comment = "Ok";

            var result = await _service.CreateAsync(project.Id, model, "client-1");

            Assert.That(result, Is.False);
        }
    }
}