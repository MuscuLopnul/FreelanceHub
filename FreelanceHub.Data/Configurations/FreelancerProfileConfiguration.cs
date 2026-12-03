using FreelanceHub.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceHub.Data.Configurations
{
    public class FreelancerProfileConfiguration
        : IEntityTypeConfiguration<FreelancerProfile>
    {
        public void Configure(EntityTypeBuilder<FreelancerProfile> builder)
        {
            builder.Property(p => p.HourlyRate)
                .HasPrecision(18, 2);

            builder.HasOne(p => p.User)
                .WithOne()
                .HasForeignKey<FreelancerProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_FreelancerProfile_HourlyRate",
                    "[HourlyRate] >= 0"));
        }
    }
}