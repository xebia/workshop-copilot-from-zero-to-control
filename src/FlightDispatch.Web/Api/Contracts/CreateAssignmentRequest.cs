namespace FlightDispatch.Web.Api.Contracts;

public record CreateAssignmentRequest(int AircraftId, int ScheduledFlightId);
