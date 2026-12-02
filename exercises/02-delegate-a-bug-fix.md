# Exercise 2: Delegate a bug fix

**Time:** 15 minutes, in pairs  
**Copilot features:** Agent.

A dispatcher reported a bug. This time you do not fix it yourself. You hand it to the agent, watch what it does, and decide whether you accept the result.

## The bug report

> **Cancel does not cancel.** On the Flights page I clicked **Unassign**, changed my mind and clicked **Cancel** in the confirmation. The aircraft was removed from the flight anyway.

## Before you start

Keep the app running at <http://localhost:5080>.

The browser tests need Chromium. A codespace already has it. On a local clone, follow **Run the tests** in the repository README once. If the browser tests cannot run on your machine, skip the test in step 2 and rely on the check in step 4.

## 1. Reproduce (2 minutes)

On the **Flights** page, click **Unassign** next to N100KH on flight KH201, then click **Cancel**.

Is the report right? Put N100KH back on KH201 with the **Assign** page.

## 2. Delegate (6 minutes)

In the Chat view, select **Agent**. Give it the bug report, not the solution. For example:

> On the Flights page, clicking Cancel in the Unassign confirmation still unassigns the aircraft. Find the cause. First add a browser test that fails because of this bug. Then fix the bug and run the browser tests.

While it works:

- Follow which files it opens and which commands it runs.
- Read each command before you approve it.

## 3. Review (4 minutes)

Read the changes before you keep them.

- Which files changed? Is the fix in the place where the bug is?
- Did the agent change a test that already existed? If so, why, and do you agree?
- Did it change anything you did not ask for?

## 4. Verify (3 minutes)

Do not take the agent's word for it.

- In the app: **Cancel** keeps the aircraft on the flight, **OK** removes it.
- Run the browser tests yourself:

```bash
dotnet test tests/FlightDispatch.PlaywrightTests
```

The unit and integration tests passed before the fix as well. What does that tell you about them?

## You are done when

- Cancel keeps the aircraft and OK unassigns it.
- The browser tests pass, including a new one for Cancel.
- You can explain every changed line.

## Reflect

- What did the agent do independently?
- What remained your responsibility?
