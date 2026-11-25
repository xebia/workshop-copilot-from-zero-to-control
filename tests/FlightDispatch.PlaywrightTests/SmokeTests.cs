using Microsoft.Playwright;
using NUnit.Framework;

namespace FlightDispatch.PlaywrightTests;

[TestFixture]
public class SmokeTests : DispatchPageTest
{
    [Test]
    public async Task Flights_Page_Shows_Seeded_Content()
    {
        await Page.GotoAsync($"{WebAppFixture.BaseUrl}/Flights");

        await Expect(Page.GetByTestId("flights-table")).ToBeVisibleAsync();
        await Expect(Page.GetByText("KH201")).ToBeVisibleAsync();

        await Page.GotoAsync($"{WebAppFixture.BaseUrl}/Aircraft");
        await Expect(Page.GetByText("N100KH")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Assigning_An_Aircraft_Shows_Success_Message()
    {
        await Page.GotoAsync($"{WebAppFixture.BaseUrl}/Assign");

        await Page.GetByTestId("aircraft-select").SelectOptionAsync(new SelectOptionValue { Value = "5" });
        await Page.GetByTestId("flight-select").SelectOptionAsync(new SelectOptionValue { Value = "3" });
        await Page.GetByTestId("assign-submit").ClickAsync();

        var status = Page.GetByTestId("status-message");
        await Expect(status).ToBeVisibleAsync();
        await Expect(status).ToContainTextAsync("Assigned");
    }
}
