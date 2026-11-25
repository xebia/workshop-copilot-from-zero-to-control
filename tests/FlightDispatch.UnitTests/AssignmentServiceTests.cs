using FlightDispatch.Web.Api.Contracts;
using FlightDispatch.Web.Services;
using Xunit;

namespace FlightDispatch.UnitTests;

public class AssignmentServiceTests
{
    [Theory]
    [InlineData(5, 3)]
    [InlineData(3, 4)]
    [InlineData(4, 1)]
    [InlineData(1, 5)]
    public async Task CreateAssignmentAsync_AllowsAnyAircraftOnAnyFlight(int aircraftId, int flightId)
    {
        using var factory = new TestDbContextFactory();
        await using var context = factory.CreateContext();
        var service = new AssignmentService(context);

        var result = await service.CreateAssignmentAsync(new CreateAssignmentRequest(aircraftId, flightId));

        // The starter applies no assignment rules: every valid aircraft/flight pairing must succeed.
        Assert.Equal(CreateAssignmentStatus.Created, result.Status);
        Assert.NotNull(result.Assignment);
        Assert.Equal(aircraftId, result.Assignment!.AircraftId);
        Assert.Equal(flightId, result.Assignment.ScheduledFlightId);
    }

    [Fact]
    public async Task CreateAssignmentAsync_PersistsRow()
    {
        using var factory = new TestDbContextFactory();

        int newId;
        await using (var context = factory.CreateContext())
        {
            var service = new AssignmentService(context);
            var result = await service.CreateAssignmentAsync(new CreateAssignmentRequest(5, 4));
            newId = result.Assignment!.Id;
        }

        await using (var context = factory.CreateContext())
        {
            var persisted = await context.AircraftAssignments.FindAsync(newId);
            Assert.NotNull(persisted);
            Assert.Equal(5, persisted!.AircraftId);
            Assert.Equal(4, persisted.ScheduledFlightId);
        }
    }

    [Fact]
    public async Task CreateAssignmentAsync_ReturnsAircraftNotFound_WhenAircraftMissing()
    {
        using var factory = new TestDbContextFactory();
        await using var context = factory.CreateContext();
        var service = new AssignmentService(context);

        var result = await service.CreateAssignmentAsync(new CreateAssignmentRequest(999, 1));

        Assert.Equal(CreateAssignmentStatus.AircraftNotFound, result.Status);
    }

    [Fact]
    public async Task CreateAssignmentAsync_ReturnsFlightNotFound_WhenFlightMissing()
    {
        using var factory = new TestDbContextFactory();
        await using var context = factory.CreateContext();
        var service = new AssignmentService(context);

        var result = await service.CreateAssignmentAsync(new CreateAssignmentRequest(1, 999));

        Assert.Equal(CreateAssignmentStatus.FlightNotFound, result.Status);
    }

    [Fact]
    public async Task RemoveAssignmentAsync_DeletesExistingAssignment()
    {
        using var factory = new TestDbContextFactory();
        await using var context = factory.CreateContext();
        var service = new AssignmentService(context);

        var removed = await service.RemoveAssignmentAsync(1);

        Assert.True(removed);
        Assert.Null(await context.AircraftAssignments.FindAsync(1));
    }

    [Fact]
    public async Task RemoveAssignmentAsync_ReturnsFalse_WhenMissing()
    {
        using var factory = new TestDbContextFactory();
        await using var context = factory.CreateContext();
        var service = new AssignmentService(context);

        Assert.False(await service.RemoveAssignmentAsync(999));
    }
}
