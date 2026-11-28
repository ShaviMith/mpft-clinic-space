using ClinicSpace.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Data.Configurations;

public class ClinicalSpaceRequestConfiguration : IEntityTypeConfiguration<ClinicalSpaceRequest>
{
    public void Configure(EntityTypeBuilder<ClinicalSpaceRequest> builder)
    {
        builder.ToTable("ClinicalSpaceRequests", t =>
            // The database check an end time before the start time
            t.HasCheckConstraint("CK_ClinicalSpaceRequests_EndAfterStart", "[EndUtc] > [StartUtc]"));

        builder.HasKey(r => r.Id);

        builder.Ignore(r => r.Reference);   

        builder.Property(r => r.CostCode).HasMaxLength(20).IsRequired();
        builder.Property(r => r.BudgetHolderName).HasMaxLength(200).IsRequired();
        builder.Property(r => r.BudgetHolderEmail).HasMaxLength(256).IsRequired();
        builder.Property(r => r.AdditionalRequirements).HasMaxLength(1000);
        builder.Property(r => r.DecisionNotes).HasMaxLength(1000);

        builder.Property(r => r.RowVersion).IsRowVersion();   

        builder.HasOne(r => r.Requester)
               .WithMany(u => u.Requests)
               .HasForeignKey(r => r.RequesterId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.DecidedByUser)
               .WithMany()
               .HasForeignKey(r => r.DecidedByUserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Building)
               .WithMany()
               .HasForeignKey(r => r.BuildingId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Status)
               .WithMany()
               .HasForeignKey(r => r.StatusId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}