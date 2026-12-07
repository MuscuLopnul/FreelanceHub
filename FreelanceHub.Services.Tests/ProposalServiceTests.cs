using FreelanceHub.Common.Enums;
using FreelanceHub.Data;
using FreelanceHub.Data.Models;
using FreelanceHub.Data.Repository;
using FreelanceHub.Services.Core;
using FreelanceHub.Web.ViewModels.Proposal;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace FreelanceHub.Services.Tests
{
    [TestFixture]
    public class ProposalServiceTests
    {
        private ApplicationDbContext _context = null!;
        private ProposalService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestHelper.CreateContext();

            _context.Categories.Add(new Category { Id = 1, Name = "Web Development" });
            _context.Users.Add(new ApplicationUser { Id = "client-1", UserName = "client1", FirstName = "Peter", LastName = "Petrov" });
            _context.Users.Add(new ApplicationUser { Id = "freelancer-1", UserName = "freelancer1", FirstName = "Nikolay", LastName = "Dimitrov" });
            _context.Users.Add(new ApplicationUser { Id = "freelancer-2", UserName = "freelancer2", FirstName = "Georgi", LastName = "Stoyanov" });
            _context.SaveChanges();

            _service = new ProposalService(
                new BaseRepository<Proposal>(_context),
                new BaseRepository<Project>(_context));
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        private Project AddProject(ProjectStatus status)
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
                ClientId = "client-1"
            };

            _context.Projects.Add(project);
            _context.SaveChanges();

            return project;
        }

        private Proposal AddProposal(Guid projectId, string freelancerId)
        {
            var proposal = new Proposal
            {
                Id = Guid.NewGuid(),
                ProjectId = projectId,
                FreelancerId = freelancerId,
                Message = "I can do this project",
                Price = 80,
                Status = ProposalStatus.Pending
            };

            _context.Proposals.Add(proposal);
            _context.SaveChanges();

            return proposal;
        }

        private ProposalFormViewModel CreateModel()
        {
            return new ProposalFormViewModel
            {
                Message = "I can do this project well",
                Price = 90
            };
        }

        [Test]
        public async Task CreateAsync_ValidModel_SavesPendingProposal()
        {
            var project = AddProject(ProjectStatus.Open);

            var result = await _service.CreateAsync(project.Id, CreateModel(), "freelancer-1");

            var proposal = await _context.Proposals.SingleAsync();

            Assert.That(result, Is.True);
            Assert.That(proposal.Status, Is.EqualTo(ProposalStatus.Pending));
        }

        [Test]
        public async Task CreateAsync_ProjectNotOpen_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Pending);

            var result = await _service.CreateAsync(project.Id, CreateModel(), "freelancer-1");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task CreateAsync_OwnProject_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Open);

            var result = await _service.CreateAsync(project.Id, CreateModel(), "client-1");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task CreateAsync_SecondProposalForSameProject_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Open);

            await _service.CreateAsync(project.Id, CreateModel(), "freelancer-1");
            var second = await _service.CreateAsync(project.Id, CreateModel(), "freelancer-1");

            Assert.That(second, Is.False);
        }

        [Test]
        public async Task CreateAsync_ShortMessage_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Open);
            var model = CreateModel();
            model.Message = "Hi";

            var result = await _service.CreateAsync(project.Id, model, "freelancer-1");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task GetForProjectAsync_Owner_ReturnsProposals()
        {
            var project = AddProject(ProjectStatus.Open);
            AddProposal(project.Id, "freelancer-1");

            var model = await _service.GetForProjectAsync(project.Id, "client-1");

            Assert.That(model, Is.Not.Null);
            Assert.That(model!.Proposals.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task AcceptAsync_ValidProposal_StartsProjectAndRejectsOthers()
        {
            var project = AddProject(ProjectStatus.Open);
            var accepted = AddProposal(project.Id, "freelancer-1");
            var other = AddProposal(project.Id, "freelancer-2");

            var result = await _service.AcceptAsync(accepted.Id, "client-1");

            Assert.That(result, Is.True);
            Assert.That(accepted.Status, Is.EqualTo(ProposalStatus.Accepted));
            Assert.That(other.Status, Is.EqualTo(ProposalStatus.Rejected));
            Assert.That(project.FreelancerId, Is.EqualTo("freelancer-1"));
            Assert.That(project.Status, Is.EqualTo(ProjectStatus.InProgress));
        }

        [Test]
        public async Task AcceptAsync_OtherClient_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Open);
            var proposal = AddProposal(project.Id, "freelancer-1");

            var result = await _service.AcceptAsync(proposal.Id, "client-2");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task RejectAsync_PendingProposal_SetsRejected()
        {
            var project = AddProject(ProjectStatus.Open);
            var proposal = AddProposal(project.Id, "freelancer-1");

            var result = await _service.RejectAsync(proposal.Id, "client-1");

            Assert.That(result, Is.True);
            Assert.That(proposal.Status, Is.EqualTo(ProposalStatus.Rejected));
        }

        [Test]
        public async Task RejectAsync_OtherClient_ReturnsFalse()
        {
            var project = AddProject(ProjectStatus.Open);
            var proposal = AddProposal(project.Id, "freelancer-1");

            var result = await _service.RejectAsync(proposal.Id, "client-2");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task GetMyProposalsAsync_ReturnsOnlyOwnProposals()
        {
            var project = AddProject(ProjectStatus.Open);
            AddProposal(project.Id, "freelancer-1");
            AddProposal(project.Id, "freelancer-2");

            var proposals = await _service.GetMyProposalsAsync("freelancer-1");

            Assert.That(proposals.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task GetMyProposalDetailsAsync_OwnerGetsDetails_OtherGetsNull()
        {
            var project = AddProject(ProjectStatus.Open);
            var proposal = AddProposal(project.Id, "freelancer-1");

            var own = await _service.GetMyProposalDetailsAsync(proposal.Id, "freelancer-1");
            var other = await _service.GetMyProposalDetailsAsync(proposal.Id, "freelancer-2");

            Assert.That(own, Is.Not.Null);
            Assert.That(own!.ClientName, Is.EqualTo("Peter Petrov"));
            Assert.That(other, Is.Null);
        }
    }
}