namespace FlightDispatch.Web.Domain;

public class ScheduledFlight
{
    public int Id { get; set; }

    public string FlightNumber { get; set; } = string.Empty;

    public string Origin { get; set; } = string.Empty;

    public string Destination { get; set; } = string.Empty;

    public DateTime DepartureTimeUtc { get; set; }

    public DateTime ArrivalTimeUtc { get; set; }

    public ICollection<AircraftAssignment> Assignments { get; set; } = new List<AircraftAssignment>();
}
