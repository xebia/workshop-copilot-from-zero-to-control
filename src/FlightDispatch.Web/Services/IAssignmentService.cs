using FlightDispatch.Web.Api.Contracts;

namespace FlightDispatch.Web.Services;

public enum CreateAssignmentStatus
{
    Created,
    AircraftNotFound,
    FlightNotFound
}

public record CreateAssignmentResult(CreateAssignmentStatus Status, AssignmentDto? Assignment);

public interface IAssignmentService
{
    Task<IReadOnlyList<AssignmentDto>> GetAssignmentsAsync(CancellationToken cancellationToken = default);

    Task<CreateAssignmentResult> CreateAssignmentAsync(CreateAssignmentRequest request, CancellationToken cancellationToken = default);

    Task<bool> RemoveAssignmentAsync(int id, CancellationToken cancellationToken = default);
}
