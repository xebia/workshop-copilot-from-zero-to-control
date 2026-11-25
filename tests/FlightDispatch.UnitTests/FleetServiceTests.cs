using FlightDispatch.Web.Services;
using Xunit;

namespace FlightDispatch.UnitTests;

public class FleetServiceTests
{
    [Fact]
    public async Task GetAircraftAsync_ReturnsAllSeededAircraft()
    {
        using var factory = new TestDbContextFactory();
        await using var context = factory.CreateContext();
        var service = new FleetService(context);

        var aircraft = await service.GetAircraftAsync();

        Assert.Equal(5, aircraft.Count);
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, aircraft.Select(a => a.Id));
        Assert.Equal("N100KH", aircraft[0].TailNumber);
    }

    [Fact]
    public async Task GetFlightsAsync_ReturnsSeededFlightsInDepartureOrderWithAssignments()
    {
        using var factory = new TestDbContextFactory();
        await using var context = factory.CreateContext();
        var service = new FleetService(context);

        var flights = await service.GetFlightsAsync();

        Assert.Equal(6, flights.Count);
        Assert.Equal(new[] { "KH201", "KH205", "KH206", "KH202", "KH203", "KH204" }, flights.Select(f => f.FlightNumber));

        var flightOne = flights.Single(f => f.Id == 1);
        Assert.Equal("KH201", flightOne.FlightNumber);
        Assert.Equal(new DateTime(2026, 8, 1, 15, 0, 0), flightOne.ArrivalTimeUtc);
        Assert.Equal(new[] { 1 }, flightOne.AssignedAircraftIds);
        var assignment = Assert.Single(flightOne.Assignments);
        Assert.Equal(1, assignment.AssignmentId);
        Assert.Equal("N100KH", assignment.TailNumber);

        var flightThree = flights.Single(f => f.Id == 3);
        Assert.Empty(flightThree.AssignedAircraftIds);
        Assert.Empty(flightThree.Assignments);
    }
}
