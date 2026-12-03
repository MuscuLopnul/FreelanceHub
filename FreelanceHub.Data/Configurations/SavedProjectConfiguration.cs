using FreelanceHub.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelanceHub.Data.Configurations
{
    public class SavedProjectConfiguration
        : IEntityTypeConfiguration<SavedProject>
    {
        public void Configure(EntityTypeBuilder<SavedProject> builder)
        {
            builder.HasKey(sp => new
            {
                sp.UserId,
                sp.ProjectId
            });

            builder.HasOne(sp => sp.User)
                .WithMany()
                .HasForeignKey(sp => sp.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sp => sp.Project)
                .WithMany()
                .HasForeignKey(sp => sp.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}