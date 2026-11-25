namespace FlightDispatch.Web.Api.Contracts;

public record FlightDto(
    int Id,
    string FlightNumber,
    string Origin,
    string Destination,
    DateTime DepartureTimeUtc,
    DateTime ArrivalTimeUtc,
    IReadOnlyList<int> AssignedAircraftIds,
    IReadOnlyList<FlightAssignmentDto> Assignments);
