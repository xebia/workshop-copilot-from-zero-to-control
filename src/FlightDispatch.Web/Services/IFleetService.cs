using FlightDispatch.Web.Api.Contracts;

namespace FlightDispatch.Web.Services;

public interface IFleetService
{
    Task<IReadOnlyList<AircraftDto>> GetAircraftAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FlightDto>> GetFlightsAsync(CancellationToken cancellationToken = default);
}
