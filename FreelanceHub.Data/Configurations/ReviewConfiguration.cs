using FreelanceHub.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceHub.Data.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasOne(r => r.Project)
                .WithMany()
                .HasForeignKey(r => r.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Client)
                .WithMany()
                .HasForeignKey(r => r.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Freelancer)
                .WithMany()
                .HasForeignKey(r => r.FreelancerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(r => r.ProjectId)
                .IsUnique();

            builder.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_Review_Rating",
                    "[Rating] BETWEEN 1 AND 5"));
        }
    }
}