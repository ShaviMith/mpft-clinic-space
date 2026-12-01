using ClinicSpace.Core.Entities;
using ClinicSpace.Core.Enums;
using ClinicSpace.Infrastructure.Data;

namespace ClinicSpace.Tests.TestHelpers;

// Known IDs so tests can refer to them
public static class TestData
{
    public const int RegionId = 1;
    public const int SiteId = 1;
    public const int OtherSiteId = 2;
    public const int BuildingId = 1;
    public const int BuildingInOtherSiteId = 2;

    public const int RequesterId = 1;
    public const int OtherRequesterId = 2;
    public const int AdminId = 3;

    public const string RequesterEmail = "riley@test.nhs.uk";

    public static void Seed(ClinicSpaceDbContext db)
    {
        // Roles and statuses already exist: they come from HasData
        db.Regions.Add(new Region { Id = RegionId, Name = "Staffordshire" });
        db.Sites.AddRange(
            new Site { Id = SiteId, RegionId = RegionId, Name = "Stafford Hub" },
            new Site { Id = OtherSiteId, RegionId = RegionId, Name = "Cannock Campus" });
        db.Buildings.AddRange(
            new Building { Id = BuildingId, SiteId = SiteId, Name = "Alder House" },
            new Building { Id = BuildingInOtherSiteId, SiteId = OtherSiteId, Name = "Cedar House" });
        db.Users.AddRange(
            new User { Id = RequesterId, FullName = "Riley Green", Email = RequesterEmail, PasswordHash = "x", RoleId = RoleId.Requester },
            new User { Id = OtherRequesterId, FullName = "Alex Evans", Email = "alex@test.nhs.uk", PasswordHash = "x", RoleId = RoleId.Requester },
            new User { Id = AdminId, FullName = "Pat Jones", Email = "pat@test.nhs.uk", PasswordHash = "x", RoleId = RoleId.Admin });
        db.SaveChanges();
    }
}