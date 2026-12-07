using FreelanceHub.Data;
using Microsoft.EntityFrameworkCore;

namespace FreelanceHub.Services.Tests
{
    public static class TestHelper
    {
        public static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }
    }
}