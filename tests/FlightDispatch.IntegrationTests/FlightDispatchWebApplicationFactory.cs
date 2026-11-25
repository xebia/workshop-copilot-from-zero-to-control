using FlightDispatch.Web.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FlightDispatch.IntegrationTests;

// Boots the real app against its own temporary SQLite file. Each test class gets a fresh database, and the
// tests in that class share it.
public class FlightDispatchWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _databasePath =
        Path.Combine(Path.GetTempPath(), $"flightdispatch-tests-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        // Program.cs reads the connection string before test configuration is applied, so overriding
        // configuration has no effect under the minimal-hosting model. Replace the DbContext registration
        // instead, because that's what the startup migration, the seed, and every request resolve.
        builder.ConfigureTestServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<FlightDispatchDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<FlightDispatchDbContext>(options =>
                options.UseSqlite($"Data Source={_databasePath}"));
        });
    }

    public Task InitializeAsync() => Task.CompletedTask;

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();
        // Pooled connections keep the file open, which blocks the delete on Windows.
        SqliteConnection.ClearAllPools();
        TryDeleteDatabaseFile();
    }

    private void TryDeleteDatabaseFile()
    {
        foreach (var suffix in new[] { string.Empty, "-shm", "-wal" })
        {
            var path = _databasePath + suffix;
            if (File.Exists(path))
            {
                try
                {
                    File.Delete(path);
                }
                catch (IOException)
                {
                }
            }
        }
    }
}
