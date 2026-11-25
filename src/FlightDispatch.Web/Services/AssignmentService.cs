using FlightDispatch.Web.Api.Contracts;
using FlightDispatch.Web.Data;
using FlightDispatch.Web.Domain;
using Microsoft.EntityFrameworkCore;

namespace FlightDispatch.Web.Services;

public class AssignmentService : IAssignmentService
{
    private readonly FlightDispatchDbContext _context;

    public AssignmentService(FlightDispatchDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AssignmentDto>> GetAssignmentsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.AircraftAssignments
            .OrderBy(x => x.Id)
            .Select(x => new AssignmentDto(x.Id, x.AircraftId, x.ScheduledFlightId, x.AssignedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<CreateAssignmentResult> CreateAssignmentAsync(CreateAssignmentRequest request, CancellationToken cancellationToken = default)
    {
        // FK existence is the only validation. Any existing aircraft may be assigned to any existing flight.
        var aircraftExists = await _context.Aircraft.AnyAsync(a => a.Id == request.AircraftId, cancellationToken);
        if (!aircraftExists)
        {
            return new CreateAssignmentResult(CreateAssignmentStatus.AircraftNotFound, null);
        }

        var flightExists = await _context.ScheduledFlights.AnyAsync(f => f.Id == request.ScheduledFlightId, cancellationToken);
        if (!flightExists)
        {
            return new CreateAssignmentResult(CreateAssignmentStatus.FlightNotFound, null);
        }

        var assignment = new AircraftAssignment
        {
            AircraftId = request.AircraftId,
            ScheduledFlightId = request.ScheduledFlightId,
            AssignedAtUtc = DateTime.UtcNow
        };

        _context.AircraftAssignments.Add(assignment);
        await _context.SaveChangesAsync(cancellationToken);

        var dto = new AssignmentDto(assignment.Id, assignment.AircraftId, assignment.ScheduledFlightId, assignment.AssignedAtUtc);
        return new CreateAssignmentResult(CreateAssignmentStatus.Created, dto);
    }

    public async Task<bool> RemoveAssignmentAsync(int id, CancellationToken cancellationToken = default)
    {
        var assignment = await _context.AircraftAssignments.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (assignment is null)
        {
            return false;
        }

        _context.AircraftAssignments.Remove(assignment);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
