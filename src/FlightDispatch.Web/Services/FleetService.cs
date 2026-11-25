using FlightDispatch.Web.Api.Contracts;
using FlightDispatch.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace FlightDispatch.Web.Services;

public class FleetService : IFleetService
{
    private readonly FlightDispatchDbContext _context;

    public FleetService(FlightDispatchDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AircraftDto>> GetAircraftAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Aircraft
            .OrderBy(a => a.Id)
            .Select(a => new AircraftDto(a.Id, a.TailNumber, a.Model, a.SeatCapacity))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FlightDto>> GetFlightsAsync(CancellationToken cancellationToken = default)
    {
        var flights = await _context.ScheduledFlights
            .OrderBy(f => f.DepartureTimeUtc)
            .ThenBy(f => f.Id)
            .Select(f => new
            {
                f.Id,
                f.FlightNumber,
                f.Origin,
                f.Destination,
                f.DepartureTimeUtc,
                f.ArrivalTimeUtc,
                Assignments = f.Assignments
                    .OrderBy(x => x.Id)
                    .Select(x => new { x.Id, x.AircraftId, x.Aircraft!.TailNumber })
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        return flights
            .Select(f => new FlightDto(
                f.Id,
                f.FlightNumber,
                f.Origin,
                f.Destination,
                f.DepartureTimeUtc,
                f.ArrivalTimeUtc,
                f.Assignments.Select(x => x.AircraftId).ToList(),
                f.Assignments.Select(x => new FlightAssignmentDto(x.AircraftId, x.TailNumber)).ToList()))
            .ToList();
    }
}
