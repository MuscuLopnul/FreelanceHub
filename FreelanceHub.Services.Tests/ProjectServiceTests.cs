using FreelanceHub.Common.Enums;
using FreelanceHub.Data;
using FreelanceHub.Data.Models;
using FreelanceHub.Data.Repository;
using FreelanceHub.Services.Core;
using FreelanceHub.Web.ViewModels.Project;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace FreelanceHub.Services.Tests
{
    [TestFixture]
    public class ProjectServiceTests
    {
        private ApplicationDbContext _context = null!;
        private ProjectService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestHelper.CreateContext();

            _context.Categories.Add(new Category { Id = 1, Name = "Web Development" });
            _context.Categories.Add(new Category { Id = 2, Name = "Graphic Design" });
            _context.SaveChanges();

            _service = new ProjectService(
                new BaseRepository<Project>(_context),
                new BaseRepository<Category>(_context));
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        private Project AddProject(ProjectStatus status, string clientId)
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
                ClientId = clientId
            };

            _context.Projects.Add(project);
            _context.SaveChanges();

            return project;
        }

        private ProjectFormViewModel CreateModel()
        {
            return new ProjectFormViewModel
            {
                Title = "New project",
                Description = "A long enough description",
                Budget = 500,
                Deadline = DateTime.Today.AddDays(5),
                CategoryId = 1
            };
        }

        [Test]
        public async Task GetCategoriesAsync_ReturnsCategoriesOrderedByName()
        {
            var categories = (await _service.GetCategoriesAsync()).ToList();

            Assert.That(categories.Count, Is.EqualTo(2));
            Assert.That(categories[0].Name, Is.EqualTo("Graphic Design"));
        }

        [Test]
        public async Task CreateAsync_ValidModel_SavesPendingProject()
        {
            var result = await _service.CreateAsync(CreateModel(), "client-1");

            var project = await _context.Projects.SingleAsync();

            Assert.That(result, Is.True);
            Assert.That(project.Status, Is.EqualTo(ProjectStatus.Pending));
        }

        [Test]
        public async Task CreateAsync_PastDeadline_ReturnsFalse()
        {
            var model = CreateModel();
            model.Deadline = DateTime.Today;

            var result = await _service.CreateAsync(model, "client-1");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task CreateAsync_BudgetZero_ReturnsFalse()
        {
            var model = CreateModel();
            model.Budget = 0;

            var result = await _service.CreateAsync(model, "client-1");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task CreateAsync_UnknownCategory_ReturnsFalse()
        {
            var model = CreateModel();
            model.CategoryId = 99;

            var result = await _service.CreateAsync(model, "client-1");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task GetMyProjectsAsync_ReturnsOnlyOwnNotDeletedProjects()
        {
            AddProject(ProjectStatus.Open, "client-1");
            AddProject(ProjectStatus.Open, "client-2");
            var deleted = AddProject(ProjectStatus.Open, "client-1");
            deleted.IsDeleted = true;
            _context.SaveChanges();

            var projects = await _service.GetMyProjectsAsync("client-1");

            Assert.That(projects.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task GetDetailsAsync_OtherClient_ReturnsNull()
        {
            var project = AddProject(ProjectStatus.Open, "client-1");

            var details = await _service.GetDetailsAsync(project.Id, "client-2");

            Assert.That(details, Is.Null);
        }

        [Test]
        public async Task DeleteAsync_PendingProject_MarksAsDeleted()
        {
            var project = AddProject(ProjectStatus.Pending, "client-1");

            var result = await _service.DeleteAsync(project.Id, "client-1");

            Assert.That(result, Is.True);
            Assert.That(project.IsDeleted, Is.True);
        }

        [Test]
        public async Task DeleteAsync_OpenProject_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Open, "client-1");

            var result = await _service.DeleteAsync(project.Id, "client-1");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task GetOpenProjectsAsync_ReturnsOnlyOpenProjects()
        {
            AddProject(ProjectStatus.Open, "client-1");
            AddProject(ProjectStatus.Pending, "client-1");

            var catalog = await _service.GetOpenProjectsAsync(null, null, 1);

            Assert.That(catalog.Projects.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task GetOpenProjectsAsync_SearchFindsProjectByTitle()
        {
            AddProject(ProjectStatus.Open, "client-1");

            var found = await _service.GetOpenProjectsAsync("Test", null, 1);
            var notFound = await _service.GetOpenProjectsAsync("Banana", null, 1);

            Assert.That(found.Projects.Count(), Is.EqualTo(1));
            Assert.That(notFound.Projects.Count(), Is.EqualTo(0));
        }

        [Test]
        public async Task GetOpenProjectsAsync_ShowsSixProjectsPerPage()
        {
            for (int i = 0; i < 8; i++)
            {
                AddProject(ProjectStatus.Open, "client-1");
            }

            var firstPage = await _service.GetOpenProjectsAsync(null, null, 1);
            var secondPage = await _service.GetOpenProjectsAsync(null, null, 2);

            Assert.That(firstPage.Projects.Count(), Is.EqualTo(6));
            Assert.That(secondPage.Projects.Count(), Is.EqualTo(2));
            Assert.That(firstPage.TotalPages, Is.EqualTo(2));
        }

        [Test]
        public async Task ChangeStatusAsync_PendingToOpen_ReturnsTrue()
        {
            var project = AddProject(ProjectStatus.Pending, "client-1");

            var result = await _service.ChangeStatusAsync(project.Id, ProjectStatus.Open);

            Assert.That(result, Is.True);
            Assert.That(project.Status, Is.EqualTo(ProjectStatus.Open));
        }

        [Test]
        public async Task ChangeStatusAsync_InvalidStatus_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Pending, "client-1");

            var result = await _service.ChangeStatusAsync(project.Id, ProjectStatus.Completed);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task GetForEditAsync_OpenProject_ReturnsNull()
        {
            var project = AddProject(ProjectStatus.Open, "client-1");

            var model = await _service.GetForEditAsync(project.Id, "client-1");

            Assert.That(model, Is.Null);
        }

        [Test]
        public async Task EditAsync_ValidModel_UpdatesProject()
        {
            var project = AddProject(ProjectStatus.Rejected, "client-1");

            var result = await _service.EditAsync(project.Id, CreateModel(), "client-1");

            Assert.That(result, Is.True);
            Assert.That(project.Title, Is.EqualTo("New project"));
            Assert.That(project.Status, Is.EqualTo(ProjectStatus.Pending));
        }

        [Test]
        public async Task EditAsync_OtherClient_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Pending, "client-1");

            var result = await _service.EditAsync(project.Id, CreateModel(), "client-2");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task GetOpenProjectDetailsAsync_OpenProject_ReturnsDetails()
        {
            var project = AddProject(ProjectStatus.Open, "client-1");

            var details = await _service.GetOpenProjectDetailsAsync(project.Id);

            Assert.That(details, Is.Not.Null);
        }

        [Test]
        public async Task CompleteAsync_InProgressProject_SetsCompleted()
        {
            var project = AddProject(ProjectStatus.InProgress, "client-1");

            var result = await _service.CompleteAsync(project.Id, "client-1");

            Assert.That(result, Is.True);
            Assert.That(project.Status,Is.EqualTo(ProjectStatus.Completed));
        }

        [Test]
        public async Task CompleteAsync_OpenProject_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Open, "client-1");

            var result = await _service.CompleteAsync(project.Id, "client-1");

            Assert.That(result, Is.False);
        }
    }
}