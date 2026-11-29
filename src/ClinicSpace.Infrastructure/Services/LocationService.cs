using ClinicSpace.Core.Interfaces;
using ClinicSpace.Core.Models;
using ClinicSpace.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Infrastructure.Services;

public class LocationService : ILocationService
{
    private readonly ClinicSpaceDbContext _db;

    public LocationService(ClinicSpaceDbContext db) => _db = db;

    public async Task<IReadOnlyList<LookupItem>> GetRegionsAsync() =>
        await _db.Regions.AsNoTracking()
            .OrderBy(r => r.Name)
            .Select(r => new LookupItem(r.Id, r.Name))
            .ToListAsync();

    public async Task<IReadOnlyList<LookupItem>> GetSitesAsync(int regionId) =>
        await _db.Sites.AsNoTracking()
            .Where(s => s.RegionId == regionId)
            .OrderBy(s => s.Name)
            .Select(s => new LookupItem(s.Id, s.Name))
            .ToListAsync();

    public async Task<IReadOnlyList<LookupItem>> GetBuildingsAsync(int siteId) =>
        await _db.Buildings.AsNoTracking()
            .Where(b => b.SiteId == siteId)
            .OrderBy(b => b.Name)
            .Select(b => new LookupItem(b.Id, b.Name))
            .ToListAsync();
}