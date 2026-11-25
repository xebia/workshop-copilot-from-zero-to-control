namespace FlightDispatch.Web.Api.Contracts;

public record AssignmentDto(int Id, int AircraftId, int ScheduledFlightId, DateTime AssignedAtUtc);
