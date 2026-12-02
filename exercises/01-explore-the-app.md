# Exercise 1: Explore the app

**Time:** 20 minutes, in pairs  
**Copilot features:** Ask and inline suggestions. Leave Agent for after the break.

You are new to this codebase. Use Copilot to find your way around, and check what it tells you. Keep a note of anything Copilot states that you cannot confirm in the code.

## Before you start

Start the app and keep it running:

```bash
dotnet run --project src/FlightDispatch.Web
```

Open <http://localhost:5080>. In a codespace, use the forwarded port 5080 from the **Ports** tab.

In VS Code, open the Chat view and select **Ask**. Ask answers questions without changing your files.

## 1. Explain a function (5 minutes)

Open `src/FlightDispatch.Web/Services/FleetService.cs` and select the `GetFlightsAsync` method. Ask Copilot to explain it.

Find out:

- In what order does the app list flights, and what happens when two flights depart at the same time?
- Why does the method build its result in two steps?

**Check:** open the **Flights** page. Does the order match Copilot's answer? For the second question: is the reason written in the code, or is Copilot guessing?

## 2. Find the relevant code (5 minutes)

N100KH is already assigned to flight KH201. Ask Copilot, without opening a file first:

> What stops a dispatcher from assigning an aircraft to a flight it is already assigned to?

Find out which files sit between the **Assign** form and the database, and which tests describe this behavior.

**Check:** on the **Assign** page, assign N100KH to KH201 again, then look at the **Flights** page. Was Copilot right? Afterwards, unassign the extra N100KH. Do not fix anything yet.

## 3. Let Copilot finish repetitive work (4 minutes)

Open `tests/FlightDispatch.IntegrationTests/ApiEndpointsTests.cs`. There is a test for posting an assignment with a missing aircraft, but none for a missing flight.

Below `PostAssignment_ReturnsNotFound_ForMissingAircraft`, type:

```csharp
[Fact]
public async Task PostAssignment_ReturnsNotFound_ForMissingFlight()
```

Wait for the grey suggestion and press **Tab** to accept it.

**Check:** read the request the test sends. Does it use an aircraft that exists (1 to 5) and a flight that does not? If both are missing, the test passes for the wrong reason. Then run:

```bash
dotnet test tests/FlightDispatch.IntegrationTests
```

## 4. Generate a test (6 minutes)

`AssignmentService.GetAssignmentsAsync` has no unit test. Open `tests/FlightDispatch.UnitTests/AssignmentServiceTests.cs` and ask Copilot to write one in the style of that file. Add the test to the file.

**Check:**

- Does it set up the database the same way as the other tests in the file?
- Do its expected values match `src/FlightDispatch.Web/Data/SeedData.cs`?

```bash
dotnet test tests/FlightDispatch.UnitTests
```

If the test fails, read the failure first. Is the test wrong, or the code?

## Stretch: document the interface

Open `src/FlightDispatch.Web/Services/IAssignmentService.cs`. Above each method, type `///` and accept Copilot's suggestion.

**Check:** does any comment promise behavior the code does not have?

## You are done when

- Both test commands pass, including your two new tests.
- You can answer the questions from tasks 1 and 2.
- You have at least one example of Copilot assuming something.

## Reflect

- Where did Copilot help?
- Where did it make assumptions?
