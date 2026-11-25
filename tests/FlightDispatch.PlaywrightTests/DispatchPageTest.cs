using FlightDispatch.Web.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

// The tests share one running app and database, so run them one at a time.
[assembly: LevelOfParallelism(1)]

namespace FlightDispatch.PlaywrightTests;

// Every browser test starts from the starter fleet, schedule, and assignments.
public abstract class DispatchPageTest : PageTest
{
    [SetUp]
    public async Task ResetDataAsync()
    {
        var options = new DbContextOptionsBuilder<FlightDispatchDbContext>()
            .UseSqlite($"Data Source={WebAppFixture.DatabasePath};Pooling=False")
            .Options;

        await using var context = new FlightDispatchDbContext(options);
        await context.AircraftAssignments.ExecuteDeleteAsync();
        await context.ScheduledFlights.ExecuteDeleteAsync();
        await context.Aircraft.ExecuteDeleteAsync();
        await context.Database.ExecuteSqlRawAsync("DELETE FROM sqlite_sequence;");
        SeedData.EnsureSeeded(context);
    }
}
