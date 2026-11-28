using ClinicSpace.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Data.Configurations;

public class SiteConfiguration : IEntityTypeConfiguration<Site>
{
    public void Configure(EntityTypeBuilder<Site> builder)
    {
        builder.ToTable("Sites");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Name).HasMaxLength(150).IsRequired();

        // Same site name can't appear twice in one region
        builder.HasIndex(s => new { s.RegionId, s.Name }).IsUnique();

        builder.HasOne(s => s.Region)
               .WithMany(r => r.Sites)
               .HasForeignKey(s => s.RegionId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}