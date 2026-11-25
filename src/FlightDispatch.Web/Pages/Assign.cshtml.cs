using FlightDispatch.Web.Api.Contracts;
using FlightDispatch.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightDispatch.Web.Pages;

public class AssignModel : PageModel
{
    private readonly IFleetService _fleetService;
    private readonly IAssignmentService _assignmentService;

    public AssignModel(IFleetService fleetService, IAssignmentService assignmentService)
    {
        _fleetService = fleetService;
        _assignmentService = assignmentService;
    }

    [BindProperty]
    public int? AircraftId { get; set; }

    [BindProperty]
    public int? ScheduledFlightId { get; set; }

    public IReadOnlyList<AircraftDto> Aircraft { get; private set; } = new List<AircraftDto>();

    public IReadOnlyList<FlightDto> Flights { get; private set; } = new List<FlightDto>();

    public string? StatusMessage { get; private set; }

    public bool IsSuccess { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadListsAsync(cancellationToken);
    }

    public async Task OnPostAsync(CancellationToken cancellationToken)
    {
        await LoadListsAsync(cancellationToken);

        if (AircraftId is null || ScheduledFlightId is null)
        {
            IsSuccess = false;
            StatusMessage = "Select both an aircraft and a flight before assigning.";
            return;
        }

        var request = new CreateAssignmentRequest(AircraftId.Value, ScheduledFlightId.Value);
        var result = await _assignmentService.CreateAssignmentAsync(request, cancellationToken);

        switch (result.Status)
        {
            case CreateAssignmentStatus.Created:
                var tailNumber = Aircraft.FirstOrDefault(a => a.Id == AircraftId.Value)?.TailNumber ?? $"#{AircraftId}";
                var flightNumber = Flights.FirstOrDefault(f => f.Id == ScheduledFlightId.Value)?.FlightNumber ?? $"#{ScheduledFlightId}";
                IsSuccess = true;
                StatusMessage = $"Assigned {tailNumber} to flight {flightNumber}.";
                AircraftId = null;
                ScheduledFlightId = null;
                break;
            case CreateAssignmentStatus.AircraftNotFound:
                IsSuccess = false;
                StatusMessage = "The selected aircraft could not be found.";
                break;
            case CreateAssignmentStatus.FlightNotFound:
                IsSuccess = false;
                StatusMessage = "The selected flight could not be found.";
                break;
        }
    }

    private async Task LoadListsAsync(CancellationToken cancellationToken)
    {
        Aircraft = await _fleetService.GetAircraftAsync(cancellationToken);
        Flights = await _fleetService.GetFlightsAsync(cancellationToken);
    }
}
