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
    }
}