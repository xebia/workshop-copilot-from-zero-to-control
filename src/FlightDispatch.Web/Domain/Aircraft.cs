namespace FlightDispatch.Web.Domain;

public class Aircraft
{
    public int Id { get; set; }

    public string TailNumber { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int SeatCapacity { get; set; }

    public ICollection<AircraftAssignment> Assignments { get; set; } = new List<AircraftAssignment>();
}
