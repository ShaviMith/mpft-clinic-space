using ClinicSpace.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Infrastructure.Data;

public class ClinicSpaceDbContext : DbContext
{
    public ClinicSpaceDbContext(DbContextOptions<ClinicSpaceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<RequestStatus> RequestStatuses => Set<RequestStatus>();
    public DbSet<ClinicalSpaceRequest> ClinicalSpaceRequests => Set<ClinicalSpaceRequest>();
    public DbSet<RequestStatusHistory> RequestStatusHistory => Set<RequestStatusHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
       
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClinicSpaceDbContext).Assembly);
    }
}