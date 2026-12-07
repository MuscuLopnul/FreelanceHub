using FreelanceHub.Common.Enums;
using FreelanceHub.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FreelanceHub.Data.Seeding
{
    public static class DatabaseSeeder
    {
        public static async Task SeedCategoriesAsync(
            ApplicationDbContext context)
        {
            string[] categories =
            {
                "Web Development",
                "Graphic Design",
                "Mobile Development",
                "Video Editing",
                "Translation",
                "Digital Marketing",
                "Software Development",
                "Writing",
                "Other"
            };

            foreach (var name in categories)
            {
                if (!await context.Categories.AnyAsync(c => c.Name == name))
                {
                    var category = new Category
                    {
                        Name = name
                    };

                    context.Categories.Add(category);
                }
            }

            await context.SaveChangesAsync();
        }

        public static async Task SeedRolesAsync(
            RoleManager<IdentityRole> roleManager)
        {
            string[] roles =
            {
                "User",
                "Administrator",
                "Manager",
                "Client",
                "Freelancer"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Could not create role: {role}");
                    }
                }
            }
        }

        public static async Task SeedUsersAsync(
            UserManager<ApplicationUser> userManager)
        {
            await CreateUserAsync(userManager, "admin@freelancehub.demo", "Ivan", "Admin", "Administrator");
            await CreateUserAsync(userManager, "client@freelancehub.demo", "Peter", "Petrov", "Client");
            await CreateUserAsync(userManager, "freelancer@freelancehub.demo", "Nikolay", "Dimitrov", "Freelancer");
        }

        public static async Task SeedDemoDataAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            if (await context.Projects.AnyAsync(p => p.Client.Email == "client@freelancehub.demo"))
            {
                return;
            }

            var client = await userManager.FindByEmailAsync("client@freelancehub.demo");
            var freelancer = await userManager.FindByEmailAsync("freelancer@freelancehub.demo");

            if (client == null || freelancer == null)
            {
                return;
            }

            var category = await context.Categories.FirstAsync(c => c.Name == "Web Development");

            string[] titles =
            {
                "Company website redesign",
                "Landing page for a startup",
                "Online store for shoes",
                "Portfolio website for a photographer",
                "Blog with comments section",
                "Admin panel for a small business",
                "Booking page for a barbershop",
                "Website for a local restaurant"
            };

            var projects = new List<Project>();

            foreach (var title in titles)
            {
                projects.Add(new Project
                {
                    Title = title,
                    Description = "Demo project: " + title + ". Please send your proposal.",
                    Budget = 500,
                    Deadline = DateTime.UtcNow.AddDays(30),
                    Status = ProjectStatus.Open,
                    CategoryId = category.Id,
                    ClientId = client.Id
                });
            }

            context.Projects.AddRange(projects);

            context.Proposals.Add(new Proposal
            {
                Project = projects[0],
                FreelancerId = freelancer.Id,
                Message = "I can build this website in two weeks.",
                Price = 450,
                Status = ProposalStatus.Pending
            });

            await context.SaveChangesAsync();
        }

        private static async Task CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string firstName,
            string lastName,
            string role)
        {
            if (await userManager.FindByEmailAsync(email) != null)
            {
                return;
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName
            };

            var result = await userManager.CreateAsync(user, "Demo2026!");

            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Could not create user: {email}");
            }

            await userManager.AddToRoleAsync(user, "User");
            await userManager.AddToRoleAsync(user, role);
        }
    }
}