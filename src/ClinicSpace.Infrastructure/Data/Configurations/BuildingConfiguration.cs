using ClinicSpace.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Data.Configurations;

public class BuildingConfiguration : IEntityTypeConfiguration<Building>
{
    public void Configure(EntityTypeBuilder<Building> builder)
    {
        builder.ToTable("Buildings");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Name).HasMaxLength(150).IsRequired();

        builder.HasIndex(b => new { b.SiteId, b.Name }).IsUnique();

        builder.HasOne(b => b.Site)
               .WithMany(s => s.Buildings)
               .HasForeignKey(b => b.SiteId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}