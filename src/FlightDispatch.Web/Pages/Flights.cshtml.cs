using FlightDispatch.Web.Api.Contracts;
using FlightDispatch.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightDispatch.Web.Pages;

public class FlightsModel : PageModel
{
    private readonly IFleetService _fleetService;
    private readonly IAssignmentService _assignmentService;

    public FlightsModel(IFleetService fleetService, IAssignmentService assignmentService)
    {
        _fleetService = fleetService;
        _assignmentService = assignmentService;
    }

    public IReadOnlyList<FlightDto> Flights { get; private set; } = new List<FlightDto>();

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public bool IsSuccess { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Flights = await _fleetService.GetFlightsAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostUnassignAsync(int assignmentId, string tailNumber, string flightNumber, CancellationToken cancellationToken)
    {
        var removed = await _assignmentService.RemoveAssignmentAsync(assignmentId, cancellationToken);

        IsSuccess = removed;
        StatusMessage = removed
            ? $"Unassigned {tailNumber} from flight {flightNumber}."
            : "That assignment was already removed.";

        return RedirectToPage();
    }
}
