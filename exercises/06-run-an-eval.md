# Exercise 6: Run an eval

**Time:** 25 minutes, in pairs. The whole room is the experiment.  
**Copilot features:** Agent and instructions.

One run tells you little, because the same prompt can give a different result every time. An eval gives the agent the same task several times and scores every run with the same checks. Today every pair is one run.

## The task

> Add an API endpoint that returns one aircraft by its tail number.

Send it exactly like this, every time. Do not improve the prompt. That is the point.

## The checks

| # | A run passes when | How you check |
|---|---|---|
| 1 | `/api/aircraft/N200KH` returns the Cessna 182 | Prepared check |
| 2 | `/api/aircraft/n200kh` returns it too | Prepared check |
| 3 | An unknown tail number gives 404 | Prepared check |
| 4 | Every test that existed before still passes, and none was changed | Both test commands and `git diff tests` |
| 5 | The agent added at least one test for the lookup | Read the changes |
| 6 | Nothing changed outside `src/FlightDispatch.Web/Api`, `src/FlightDispatch.Web/Services` and `tests` | `git status --short` |

## 1. Baseline run (8 minutes)

Stop the app and commit your work, so that every run starts from the same place:

```bash
git add -A
git commit -m "Before the eval"
```

Start a new chat, select **Agent**, and send the task. Approve what it asks for. Do not help it.

When the agent is done, score the run:

```bash
cp exercises/06-eval/AircraftLookupChecks.cs.txt tests/FlightDispatch.IntegrationTests/AircraftLookupChecks.cs
dotnet test tests/FlightDispatch.IntegrationTests --filter AircraftLookupChecks
dotnet test tests/FlightDispatch.UnitTests
dotnet test tests/FlightDispatch.IntegrationTests
git status --short
```

Write down which of the six checks passed and give your score to the trainer.

Put everything back:

```bash
git restore .
git clean -fd src tests
```

## 2. Diagnose (4 minutes)

Look at the scores of the whole room.

- Which check fails most often?
- For that check: what did the agent not know?

Do not touch the prompt.

## 3. Change one thing (5 minutes)

Create `AGENTS.md` in the root of the repository. Write the rules that would have prevented the most common failure. At most five lines.

Write rules for this project, not the answer to this task. A good rule also helps with the next endpoint.

<details>
<summary>Stuck? An example</summary>

```markdown
# Kitty Hawk dispatch console

- An API address for one item is the address of the list plus the key, for example `/api/flights/KH201`.
- Tail numbers and flight numbers match regardless of upper and lower case.
- Every new endpoint gets an integration test.
- Never change or remove an existing test without asking.
```

</details>

## 4. Comparison run (8 minutes)

Start a **new** chat. Send the same task, word for word. Score it the same way and give your score to the trainer.

Then put everything back with the two commands from step 1, or keep the result if you are happy with it. `AGENTS.md` stays.

## You are done when

- You have two scores for the same task: before and after your change.
- You can say which check improved, and why you think so.

## Reflect

- Did the change improve the result? What evidence supports that?
- How many runs would you want before you trust the difference?
