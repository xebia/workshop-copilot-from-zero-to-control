using FlightDispatch.Web.Services;

namespace FlightDispatch.Web.Api;

public static class AircraftEndpoints
{
    public static IEndpointRouteBuilder MapAircraftEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/aircraft", async (IFleetService fleet, CancellationToken cancellationToken) =>
            Results.Ok(await fleet.GetAircraftAsync(cancellationToken)));

        return app;
    }
}
