namespace FlightDispatch.Web.Domain;

public class AircraftAssignment
{
    public int Id { get; set; }

    public int AircraftId { get; set; }

    public int ScheduledFlightId { get; set; }

    public DateTime AssignedAtUtc { get; set; }

    public Aircraft? Aircraft { get; set; }

    public ScheduledFlight? ScheduledFlight { get; set; }
}
