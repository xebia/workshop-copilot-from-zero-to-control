# Exercise 4: Review a change

**Time:** 30 minutes, in pairs  
**Copilot features:** none at first. You are the reviewer. Ask and Agent come in at step 4.

A colleague gave this ticket to an agent and went for lunch:

> **Fleet availability.** Show on the Fleet page whether each aircraft is available. An aircraft is available when it is not assigned to any flight.

The agent reported:

> Done. The Fleet page has a new Availability column. I added a unit test. One assertion failed at first, because KH201 has already departed, so I updated it. All unit and integration tests pass.

Your colleague asks you to approve the change.

## Before you start

Stop the app. Commit your work so far, so that this change stands on its own:

```bash
git add -A
git commit -m "Exercises 1 to 3"
```

Apply the agent's change:

```bash
git apply exercises/04-fleet-availability.patch
```

If the patch does not apply, your earlier work changed the same lines. Review on a clean branch instead:

```bash
git switch -c exercise-4 origin/main
git apply exercises/04-fleet-availability.patch
```

If that fails too, open `exercises/04-fleet-availability.patch` and do steps 1 and 4 by reading it.

## 1. Read the change (8 minutes)

Open Source Control and read all four changed files. Do not run anything yet, and do not ask Copilot.

- What did the ticket ask for?
- Which rule does the code apply? Is it the rule in the ticket?
- Is there a change the ticket did not ask for?

Write down what you would ask your colleague.

## 2. Check the evidence (5 minutes)

```bash
dotnet test tests/FlightDispatch.UnitTests
dotnet test tests/FlightDispatch.IntegrationTests
```

Everything passes. What does that prove? Read the new test line by line, including its comments.

## 3. Look at the behaviour (5 minutes)

Start the app:

```bash
dotnet run --project src/FlightDispatch.Web
```

Open the **Fleet** page, then the **Flights** page. Do the two pages agree? Which aircraft should not be available?

## 4. Find out why nobody noticed (5 minutes)

- Which test should have failed?
- What did the agent do when it failed?
- Where does the idea come from that a departed flight does not count? Is it in the ticket?

Now ask Copilot, in **Ask**, to explain what `GetAircraftAsync` returns for an aircraft whose only flight departed yesterday. Does it reach the same conclusion as you?

## 5. Decide (7 minutes)

Stop the app and choose:

- **Reject.** Run `git restore .` and write two sentences to your colleague: what is wrong, and the evidence.
- **Correct.** In a new chat, in **Agent**, say exactly what is wrong and what done looks like. Then review and verify again: the Fleet page no longer shows N100KH and N200KH as available, the tests pass, and no test describes the wrong rule.

Commit the corrected change, or make sure the rejected one is gone, so that you start the next exercise clean.

## You are done when

- You can name the rule the ticket asked for and the rule the agent built.
- You can point at the line in a test that made the wrong rule look right.
- You found the change nobody asked for.
- You made a decision and can defend it.

## Reflect

- What evidence was missing?
- How could the failure have been prevented?
