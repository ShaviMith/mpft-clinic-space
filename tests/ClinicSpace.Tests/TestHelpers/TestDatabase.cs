using ClinicSpace.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Tests.TestHelpers;

// A fresh in-memory SQLite database for each test. It lives while the connection is open.
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public TestDatabase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        using var db = CreateContext();
        db.Database.EnsureCreated();
        TestData.Seed(db);
    }

    public ClinicSpaceDbContext CreateContext() =>
        new TestDbContext(new DbContextOptionsBuilder<ClinicSpaceDbContext>()
            .UseSqlite(_connection)
            .Options);

    public void Dispose() => _connection.Dispose();
}