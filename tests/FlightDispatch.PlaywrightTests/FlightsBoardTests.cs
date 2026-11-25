using Microsoft.Playwright;
using NUnit.Framework;

namespace FlightDispatch.PlaywrightTests;

[TestFixture]
public class FlightsBoardTests : DispatchPageTest
{
    [Test]
    public async Task Flights_Are_Listed_In_Departure_Order()
    {
        await Page.GotoAsync($"{WebAppFixture.BaseUrl}/Flights");

        var rows = Page.GetByTestId("flight-row");
        await Expect(rows).ToHaveCountAsync(6);
        await Expect(rows.First).ToContainTextAsync("KH201");
        await Expect(rows.Nth(1)).ToContainTextAsync("KH205");
    }

    [Test]
    public async Task Unassign_Removes_Aircraft_From_Flight()
    {
        await Page.GotoAsync($"{WebAppFixture.BaseUrl}/Flights");

        var flightRow = Page.GetByTestId("flight-row").Filter(new() { HasText = "KH201" });
        await flightRow.GetByRole(AriaRole.Button, new() { Name = "Unassign N100KH from KH201" }).ClickAsync();

        await Expect(Page.GetByTestId("status-message")).ToContainTextAsync("Unassigned N100KH from flight KH201");
        await Expect(flightRow).ToContainTextAsync("None");
    }
}
