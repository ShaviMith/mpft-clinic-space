using ClinicSpace.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Data.Configurations;

public class RequestStatusHistoryConfiguration : IEntityTypeConfiguration<RequestStatusHistory>
{
    public void Configure(EntityTypeBuilder<RequestStatusHistory> builder)
    {
        builder.ToTable("RequestStatusHistory");
        builder.HasKey(h => h.Id);

        
        builder.HasOne(h => h.Request)
               .WithMany(r => r.History)
               .HasForeignKey(h => h.RequestId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(h => h.ChangedByUser)
               .WithMany()
               .HasForeignKey(h => h.ChangedByUserId)
               .OnDelete(DeleteBehavior.Restrict);

    
        builder.HasOne<RequestStatus>()
               .WithMany()
               .HasForeignKey(h => h.FromStatusId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<RequestStatus>()
               .WithMany()
               .HasForeignKey(h => h.ToStatusId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}