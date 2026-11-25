using FlightDispatch.Web.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FlightDispatch.UnitTests;

// Provides an isolated, seeded in-memory SQLite context per test.
public sealed class TestDbContextFactory : IDisposable
{
    private readonly SqliteConnection _connection;

    public TestDbContextFactory(bool seed = true)
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<FlightDispatchDbContext>()
            .UseSqlite(_connection)
            .Options;

        using (var context = new FlightDispatchDbContext(options))
        {
            context.Database.EnsureCreated();
            if (seed)
            {
                SeedData.EnsureSeeded(context);
            }
        }

        _options = options;
    }

    private readonly DbContextOptions<FlightDispatchDbContext> _options;

    public FlightDispatchDbContext CreateContext() => new(_options);

    public void Dispose() => _connection.Dispose();
}
