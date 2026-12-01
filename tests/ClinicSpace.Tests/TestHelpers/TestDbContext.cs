using ClinicSpace.Core.Entities;
using ClinicSpace.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Tests.TestHelpers;

// SQLite has no SQL Server "rowversion" type, so in tests RowVersion is treated as a plain column.
public class TestDbContext : ClinicSpaceDbContext
{
    public TestDbContext(DbContextOptions<ClinicSpaceDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ClinicalSpaceRequest>()
            .Property(r => r.RowVersion)
            .ValueGeneratedNever()
            .IsConcurrencyToken(false);
    }
}