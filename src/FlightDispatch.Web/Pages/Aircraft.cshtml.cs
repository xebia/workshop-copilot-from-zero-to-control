using FlightDispatch.Web.Api.Contracts;
using FlightDispatch.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightDispatch.Web.Pages;

public class AircraftModel : PageModel
{
    private readonly IFleetService _fleetService;

    public AircraftModel(IFleetService fleetService)
    {
        _fleetService = fleetService;
    }

    public IReadOnlyList<AircraftDto> Aircraft { get; private set; } = new List<AircraftDto>();

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Aircraft = await _fleetService.GetAircraftAsync(cancellationToken);
    }
}
