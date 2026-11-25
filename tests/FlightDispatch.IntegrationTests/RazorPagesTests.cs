using System.Net;
using Xunit;

namespace FlightDispatch.IntegrationTests;

public class RazorPagesTests : IClassFixture<FlightDispatchWebApplicationFactory>
{
    private readonly FlightDispatchWebApplicationFactory _factory;

    public RazorPagesTests(FlightDispatchWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Aircraft")]
    [InlineData("/Flights")]
    [InlineData("/Assign")]
    public async Task Page_ReturnsSuccess(string url)
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task AircraftPage_ShowsSeededTailNumber()
    {
        var client = _factory.CreateClient();

        var html = await client.GetStringAsync("/Aircraft");

        Assert.Contains("N100KH", html);
    }

    [Fact]
    public async Task FlightsPage_ShowsSeededFlightNumber()
    {
        var client = _factory.CreateClient();

        var html = await client.GetStringAsync("/Flights");

        Assert.Contains("KH201", html);
    }
}
