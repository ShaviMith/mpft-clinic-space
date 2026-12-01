using ClinicSpace.Core.Entities;
using ClinicSpace.Core.Enums;
using ClinicSpace.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace ClinicSpace.Tests.TestHelpers;

// Starts the real web app in memory, with SQLite instead of SQL Server and test sign-in
public class TestWebAppFactory : WebApplicationFactory<Program>
{
    public const int OtherUsersRequestId = 1;

    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");   // not Development, so the SQL Server seeder doesn't run
        builder.UseSetting("ConnectionStrings:ClinicSpace", "not-used-in-tests");

        builder.ConfigureTestServices(services =>
        {
            _connection.Open();

            services.RemoveAll<DbContextOptions<ClinicSpaceDbContext>>();
            services.RemoveAll<ClinicSpaceDbContext>();
            services.AddScoped<ClinicSpaceDbContext>(_ =>
                new TestDbContext(new DbContextOptionsBuilder<ClinicSpaceDbContext>().UseSqlite(_connection).Options));

            services.AddAuthentication()
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });

            // Read the user from the test header; challenges and forbids still use the real cookie redirects
            services.PostConfigure<AuthenticationOptions>(o => o.DefaultAuthenticateScheme = TestAuthHandler.SchemeName);
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ClinicSpaceDbContext>();
        db.Database.EnsureCreated();
        TestData.Seed(db);

        // A request that belongs to the OTHER requester
        db.ClinicalSpaceRequests.Add(new ClinicalSpaceRequest
        {
            Id = OtherUsersRequestId,
            RequesterId = TestData.OtherRequesterId,
            BuildingId = TestData.BuildingId,
            CostCode = "X1",
            BudgetHolderName = "B",
            BudgetHolderEmail = "b@test.nhs.uk",
            StartUtc = DateTime.UtcNow.AddDays(1),
            EndUtc = DateTime.UtcNow.AddDays(1).AddHours(1),
            StatusId = RequestStatusId.Submitted,
            TermsAcceptedUtc = DateTime.UtcNow,
            CreatedUtc = DateTime.UtcNow,
            UpdatedUtc = DateTime.UtcNow
        });
        db.SaveChanges();

        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _connection.Dispose();
    }
}