using Xunit;

namespace FlightDispatch.UnitTests;

public class SeedDataTests
{
    [Fact]
    public async Task Seed_ProducesExpectedCountsAndIds()
    {
        using var factory = new TestDbContextFactory();
        await using var context = factory.CreateContext();

        Assert.Equal(5, context.Aircraft.Count());
        Assert.Equal(6, context.ScheduledFlights.Count());
        Assert.Equal(2, context.AircraftAssignments.Count());

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, context.Aircraft.OrderBy(a => a.Id).Select(a => a.Id));
        Assert.Equal(new[] { "N100KH", "N200KH", "N300KH", "N400KH", "N500KH" },
            context.Aircraft.OrderBy(a => a.Id).Select(a => a.TailNumber));
    }

    [Fact]
    public async Task Seed_IsIdempotent_WhenDataAlreadyPresent()
    {
        using var factory = new TestDbContextFactory();
        await using var context = factory.CreateContext();

        FlightDispatch.Web.Data.SeedData.EnsureSeeded(context);

        Assert.Equal(5, context.Aircraft.Count());
        Assert.Equal(2, context.AircraftAssignments.Count());
    }
}
