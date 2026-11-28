using ClinicSpace.Core.Entities;
using ClinicSpace.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSpace.Infrastructure.Data.Configurations;

public class RequestStatusConfiguration : IEntityTypeConfiguration<RequestStatus>
{
    public void Configure(EntityTypeBuilder<RequestStatus> builder)
    {
        builder.ToTable("RequestStatuses");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.Name).HasMaxLength(50).IsRequired();
        builder.HasIndex(s => s.Name).IsUnique();

        builder.HasData(
            new RequestStatus { Id = RequestStatusId.Submitted, Name = "Submitted" },
            new RequestStatus { Id = RequestStatusId.Accepted, Name = "Accepted" },
            new RequestStatus { Id = RequestStatusId.Rejected, Name = "Rejected" });
    }
}