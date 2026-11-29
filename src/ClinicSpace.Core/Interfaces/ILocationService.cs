using ClinicSpace.Core.Models;

namespace ClinicSpace.Core.Interfaces;

public interface ILocationService
{
    Task<IReadOnlyList<LookupItem>> GetRegionsAsync();
    Task<IReadOnlyList<LookupItem>> GetSitesAsync(int regionId);
    Task<IReadOnlyList<LookupItem>> GetBuildingsAsync(int siteId);
}