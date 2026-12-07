using FreelanceHub.Data;
using FreelanceHub.Data.Models;
using FreelanceHub.Data.Seeding;
using FreelanceHub.Data.Repository;
using FreelanceHub.Data.Repository.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FreelanceHub.Services.Core;
using FreelanceHub.Services.Core.Interfaces;
using FreelanceHub.Chat;

namespace FreelanceHub.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration
                .GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();
            builder.Services.AddScoped(
              typeof(IRepository<>),
              typeof(BaseRepository<>));
            builder.Services.AddScoped<IProjectService, ProjectService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IProposalService, ProposalService>();
            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<IProfileService, ProfileService>();
            builder.Services.AddSignalR(options =>
            {
                options.EnableDetailedErrors = builder.Environment.IsDevelopment();
            });

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                var roleManager = scope.ServiceProvider
                    .GetRequiredService<RoleManager<IdentityRole>>();

                var userManager = scope.ServiceProvider
                    .GetRequiredService<UserManager<ApplicationUser>>();

                await context.Database.MigrateAsync();

                await DatabaseSeeder.SeedCategoriesAsync(context);
                await DatabaseSeeder.SeedRolesAsync(roleManager);
                await DatabaseSeeder.SeedUsersAsync(userManager);
                await DatabaseSeeder.SeedDemoDataAsync(context, userManager);

                if (app.Environment.IsDevelopment())
                {
                    var adminEmail = app.Configuration["AdminEmail"];

                    if (!string.IsNullOrEmpty(adminEmail))
                    {
                        var admin = await userManager.FindByEmailAsync(adminEmail);

                        if (admin != null && !await userManager.IsInRoleAsync(admin, "Administrator"))
                        {
                            var result = await userManager.AddToRoleAsync(admin, "Administrator");

                            if (!result.Succeeded)
                            {
                                throw new InvalidOperationException(
                                    "Could not assign administrator role.");
                            }
                        }
                    }
                }
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error/Index/500");
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/Error/Index/{0}");
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.MapRazorPages();
            app.MapHub<ChatHub>("/chatHub");

            app.Run();
        }
    }
}