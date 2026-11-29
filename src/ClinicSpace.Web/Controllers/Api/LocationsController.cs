using ClinicSpace.Core.Interfaces;
using ClinicSpace.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.Web.Controllers.Api;

[ApiController]
[Route("api")]
public class LocationsController : ControllerBase
{
    private readonly ILocationService _locations;

    public LocationsController(ILocationService locations) => _locations = locations;

    // GET /api/regions
    [HttpGet("regions")]
    public async Task<ActionResult<IReadOnlyList<LookupItem>>> GetRegions() =>
        Ok(await _locations.GetRegionsAsync());

    // GET /api/regions/3/sites
    [HttpGet("regions/{regionId:int}/sites")]
    public async Task<ActionResult<IReadOnlyList<LookupItem>>> GetSites(int regionId) =>
        Ok(await _locations.GetSitesAsync(regionId));

    // GET /api/sites/7/buildings
    [HttpGet("sites/{siteId:int}/buildings")]
    public async Task<ActionResult<IReadOnlyList<LookupItem>>> GetBuildings(int siteId) =>
        Ok(await _locations.GetBuildingsAsync(siteId));
}