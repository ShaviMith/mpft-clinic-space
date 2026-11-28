using ClinicSpace.Core.Entities;
using ClinicSpace.Core.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ClinicSpace.Infrastructure.Data.Seeding;

public static class DbSeeder
{
    public static async Task SeedAsync(ClinicSpaceDbContext db, IPasswordHasher<User> hasher, ILogger logger)
    {
        // Creates the database / applies any new migrations
        await db.Database.MigrateAsync();

        if (!await db.Regions.AnyAsync())
        {
            await SeedLocationsAsync(db);
            logger.LogInformation("Seeded locations from buildings.csv");
        }

        if (!await db.Users.AnyAsync())
        {
            await SeedUsersAsync(db, hasher);
            logger.LogInformation("Seeded users from users.csv");
        }
    }

    private static async Task SeedLocationsAsync(ClinicSpaceDbContext db)
    {
        var regions = new Dictionary<string, Region>(StringComparer.OrdinalIgnoreCase);
        var sites = new Dictionary<string, Site>(StringComparer.OrdinalIgnoreCase);

        foreach (var columns in ReadCsv("buildings.csv"))
        {
            var regionName = columns[0];
            var siteName = columns[1];
            var buildingName = columns[2];

            // Create each region 
            if (!regions.TryGetValue(regionName, out var region))
            {
                region = new Region { Name = regionName };
                regions[regionName] = region;
                db.Regions.Add(region);
            }

            // Create each site within its region
            var siteKey = $"{regionName}|{siteName}";
            if (!sites.TryGetValue(siteKey, out var site))
            {
                site = new Site { Name = siteName, Region = region };
                sites[siteKey] = site;
                db.Sites.Add(site);
            }

            db.Buildings.Add(new Building { Name = buildingName, Site = site });
        }

        // One save: EF inserts regions, then sites, then buildings, and fills in the foreign keys
        await db.SaveChangesAsync();
    }

    private static async Task SeedUsersAsync(ClinicSpaceDbContext db, IPasswordHasher<User> hasher)
    {
        foreach (var columns in ReadCsv("users.csv"))
        {
            var user = new User
            {
                FullName = columns[0],
                Email = columns[1].ToLowerInvariant(),
                RoleId = Enum.Parse<RoleId>(columns[2], ignoreCase: true),
                IsActive = true
            };

            // Only the hash is stored, never the plain password
            user.PasswordHash = hasher.HashPassword(user, columns[3]);

            db.Users.Add(user);
        }

        await db.SaveChangesAsync();
    }

    // Reads an embedded CSV, skips the header row and blank lines, returns trimmed columns
    private static IEnumerable<string[]> ReadCsv(string fileName)
    {
        var assembly = typeof(DbSeeder).Assembly;
        var resourceName = assembly.GetManifestResourceNames()
            .Single(name => name.EndsWith(fileName, StringComparison.OrdinalIgnoreCase));

        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var reader = new StreamReader(stream);

        reader.ReadLine(); // skip header

        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            yield return line.Split(',').Select(c => c.Trim()).ToArray();
        }
    }
}