using ClinicSpace.Core.Entities;
using ClinicSpace.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();   //choose 1 and 2
        builder.Property(r => r.Name).HasMaxLength(50).IsRequired();
        builder.HasIndex(r => r.Name).IsUnique();

        // Lookup rows created by the migration
        builder.HasData(
            new Role { Id = RoleId.Admin, Name = "Admin" },
            new Role { Id = RoleId.Requester, Name = "Requester" });
    }
}