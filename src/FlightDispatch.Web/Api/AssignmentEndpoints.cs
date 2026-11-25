using FlightDispatch.Web.Api.Contracts;
using FlightDispatch.Web.Services;

namespace FlightDispatch.Web.Api;

public static class AssignmentEndpoints
{
    public static IEndpointRouteBuilder MapAssignmentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/assignments", async (IAssignmentService assignments, CancellationToken cancellationToken) =>
            Results.Ok(await assignments.GetAssignmentsAsync(cancellationToken)));

        app.MapPost("/api/assignments", async (
            CreateAssignmentRequest request,
            IAssignmentService assignments,
            CancellationToken cancellationToken) =>
        {
            var result = await assignments.CreateAssignmentAsync(request, cancellationToken);
            return result.Status switch
            {
                CreateAssignmentStatus.Created => Results.Created($"/api/assignments/{result.Assignment!.Id}", result.Assignment),
                CreateAssignmentStatus.AircraftNotFound => Results.NotFound(new { message = "Aircraft not found." }),
                CreateAssignmentStatus.FlightNotFound => Results.NotFound(new { message = "Flight not found." }),
                _ => Results.BadRequest()
            };
        });

        app.MapDelete("/api/assignments/{id:int}", async (
            int id,
            IAssignmentService assignments,
            CancellationToken cancellationToken) =>
        {
            var removed = await assignments.RemoveAssignmentAsync(id, cancellationToken);
            return removed ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
