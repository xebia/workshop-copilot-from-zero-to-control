using System.Net;
using System.Net.Http.Json;
using FlightDispatch.Web.Api.Contracts;
using Xunit;

namespace FlightDispatch.IntegrationTests;

public class ApiEndpointsTests : IClassFixture<FlightDispatchWebApplicationFactory>
{
    private readonly FlightDispatchWebApplicationFactory _factory;

    public ApiEndpointsTests(FlightDispatchWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAircraft_ReturnsSeededFleet()
    {
        var client = _factory.CreateClient();

        var aircraft = await client.GetFromJsonAsync<List<AircraftDto>>("/api/aircraft");

        Assert.NotNull(aircraft);
        Assert.Equal(5, aircraft!.Count);
    }

    [Fact]
    public async Task GetFlights_ReturnsSeededFlights()
    {
        var client = _factory.CreateClient();

        var flights = await client.GetFromJsonAsync<List<FlightDto>>("/api/flights");

        Assert.NotNull(flights);
        Assert.Equal(6, flights!.Count);
    }

    [Fact]
    public async Task GetAssignments_ReturnsSeededAssignments()
    {
        var client = _factory.CreateClient();

        var assignments = await client.GetFromJsonAsync<List<AssignmentDto>>("/api/assignments");

        Assert.NotNull(assignments);
        // The two seeded assignments must always be present (other tests may add more to the shared database).
        Assert.Contains(assignments!, a => a is { Id: 1, AircraftId: 1, ScheduledFlightId: 1 });
        Assert.Contains(assignments!, a => a is { Id: 2, AircraftId: 2, ScheduledFlightId: 2 });
    }

    [Fact]
    public async Task PostAssignment_CreatesRow_AndIsReturnedByGet()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/assignments", new CreateAssignmentRequest(3, 3));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<AssignmentDto>();
        Assert.NotNull(created);
        Assert.Equal(3, created!.AircraftId);
        Assert.Equal(3, created.ScheduledFlightId);

        var assignments = await client.GetFromJsonAsync<List<AssignmentDto>>("/api/assignments");
        Assert.Contains(assignments!, a => a.Id == created.Id);
    }

    [Fact]
    public async Task PostAssignment_AllowsAnyAircraftOnAnyFlight()
    {
        var client = _factory.CreateClient();

        // The starter places no restriction on which aircraft can be assigned to a flight.
        var response = await client.PostAsJsonAsync("/api/assignments", new CreateAssignmentRequest(5, 1));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task PostAssignment_ReturnsNotFound_ForMissingAircraft()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/assignments", new CreateAssignmentRequest(999, 1));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAssignment_RemovesRow()
    {
        var client = _factory.CreateClient();

        var created = await (await client.PostAsJsonAsync("/api/assignments", new CreateAssignmentRequest(4, 4)))
            .Content.ReadFromJsonAsync<AssignmentDto>();

        var deleteResponse = await client.DeleteAsync($"/api/assignments/{created!.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }
}
