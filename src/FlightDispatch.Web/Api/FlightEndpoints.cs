using FlightDispatch.Web.Services;

namespace FlightDispatch.Web.Api;

public static class FlightEndpoints
{
    public static IEndpointRouteBuilder MapFlightEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/flights", async (IFleetService fleet, CancellationToken cancellationToken) =>
            Results.Ok(await fleet.GetFlightsAsync(cancellationToken)));

        return app;
    }
}
