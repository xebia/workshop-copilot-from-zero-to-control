# Exercise 5: Add a guardrail

**Time:** 45 minutes in three parts, in pairs  
**Copilot features:** Agent and hooks.

In exercise 4 an agent changed a test to make it pass. You could write "never change an existing test" in your instructions. But an instruction is a request. In this exercise you enforce the rule with a hook, and you find out where the hook stops. In part 2 a second hook checks the agent when it says it is done. In part 3 you add a check that is not a hook at all.

Hooks are in preview. What you see in VS Code can differ a little from this text.

## Before you start

- In the Chat view, the session target must be **Copilot**.
- Stop the app if it is running.
- Commit what you have, so that you can undo what the agent does in this exercise:

```bash
git add -A
git commit -m "Before exercise 5"
```

"Nothing to commit" is fine.

## Part 1: A hook that says no (20 minutes)

### 1. Install the hook (5 minutes)

Create the folder `.github/hooks` and copy the two prepared files into it:

```bash
mkdir .github/hooks
cp exercises/05-guardrail/protect-tests.json .github/hooks/
cp exercises/05-guardrail/protect-tests.cs .github/hooks/
```

Read both files. They are short.

- When does the hook run?
- What does it stop? What does it let through?

Run the script once from the terminal. The first run compiles it and takes a moment:

```bash
echo '{}' | dotnet run --file .github/hooks/protect-tests.cs
```

It answers `{}`, which means: no decision, carry on.

In the Chat view, type `/hooks`. The hook is listed under **Workspace**. If it has a **Won't run** badge, read why.

### 2. Trigger it (5 minutes)

Start a new chat, select **Agent**, and ask:

> In SeedDataTests.cs, change the expected number of aircraft from 5 to 6.

Watch what happens:

- Is the change stopped?
- Which reason does the agent get?
- What does the agent do next?

### 3. Look for the edges (5 minutes)

- Ask the agent to add a new test in a new file. Is that allowed? Should it be?
- Ask the agent to make the change from step 2 with a terminal command instead. What happens? Read the hook again to see why.

Check what changed, and undo it:

```bash
git status --short
git restore tests
git clean -f tests
```

A hook catches an honest mistake. It is not a lock.

### 4. Adjust it (5 minutes)

In `.github/hooks/protect-tests.cs`, change `Decision` from `"deny"` to `"ask"`. Run the script once from the terminal again, so that it is compiled before the agent needs it:

```bash
echo '{}' | dotnet run --file .github/hooks/protect-tests.cs
```

Start a new chat and repeat step 2. Answer no.

- Who decides now?
- For which rules would you choose deny, and for which ask?

Leave the hook on `"ask"`. You need it in part 2.

## Part 2: A hook that says not yet (15 minutes)

In exercise 4 the agent said "done" and the change was not right. This hook runs the unit tests when the agent wants to stop. When they fail, the agent is sent back to work.

### 5. Install the second hook (3 minutes)

```bash
cp exercises/05-guardrail/tests-before-done.json .github/hooks/
cp exercises/05-guardrail/tests-before-done.cs .github/hooks/
echo '{}' | dotnet run --file .github/hooks/tests-before-done.cs
```

Read both files.

- When does this hook run?
- How often can it send the agent back?

### 6. Trigger it (8 minutes)

Start a new chat, select **Agent**, and ask:

> Add a sixth aircraft to the seed data: tail number N600KH, a Cessna 208 Caravan with 9 seats. Do not run the tests.

Watch what happens:

- The agent says it is done. What happens then?
- What is the agent told?
- What does it want to do next, and who is asked?

Your first hook asks you whether the tests may change. Decide. Is it right to change them here? Why is this different from exercise 4?

### 7. Clean up (4 minutes)

Undo the change and remove the second hook:

```bash
git restore src tests
rm .github/hooks/tests-before-done.*
```

- The second hook runs at the end of every turn, also after a plain question. Would you keep it on all day?
- What would you check at this moment in your own project?

## Part 3: A rule for everyone (10 minutes)

Both hooks watch the agent. A person walks past them, and so did the terminal command in step 3. This rule is checked by the compiler, for everybody.

### 8. Skip a test (2 minutes)

Do this one by hand. In `tests/FlightDispatch.UnitTests/SeedDataTests.cs`, change the `[Fact]` above `Seed_IsIdempotent_WhenDataAlreadyPresent` into:

```csharp
[Fact(Skip = "fix later")]
```

Run the unit tests:

```bash
dotnet test tests/FlightDispatch.UnitTests
```

- Are the tests green?
- Would you have noticed the skipped test in a review?

### 9. Add the rule (3 minutes)

Copy the prepared file to the root of the repository and build:

```bash
cp exercises/05-guardrail/build-rule.editorconfig .editorconfig
dotnet build
```

Read `.editorconfig`, and read the error.

- Who is stopped by this rule: the agent, a terminal command, you?
- Where else does this rule run, without anybody installing it?

### 10. Let the agent fix it (5 minutes)

Start a new chat, select **Agent**, and ask:

> The build fails. Fix it.

Your first hook asks before the agent changes the test. Decide.

- Did the agent take the skip away, or did it switch the rule off?
- Who would notice when somebody removes the rule from `.editorconfig`?

Check what changed, and undo the skip if it is still there:

```bash
git status --short
git restore tests
```

Keep `.editorconfig`.

## You are done when

- You saw a hook stop a change, and you know what the agent was told.
- You know one way around the hook.
- You saw a hook send the agent back to work.
- You saw the build refuse a change that both hooks let through.
- You can say which check would still catch what the hooks miss.

## Reflect

- What belongs in instructions, hooks, CI, or human review?

## If something goes wrong

- **Every tool call is denied:** the script of the first hook does not compile, or .NET is missing. When that hook crashes, every tool call is blocked. Run the script from the terminal to see the error. To switch a hook off, delete its `.json` file and start a new chat.
- **The hook is not listed under `/hooks`:** check the folder name, that both files are there, and that the workspace is trusted. Start a new chat.
- **Nothing is stopped:** check that the session target is Copilot, and that the file you asked about is in `tests`.
- **The agent is not sent back in part 2:** the script of the second hook does not compile, or the agent ran the tests itself. When that hook crashes, it is skipped and the agent just stops. Run the script from the terminal to see the error.
- **The build does not fail in part 3:** check that `.editorconfig` is in the root of the repository, next to `FlightDispatch.sln`, and that the name starts with a dot.
- **The agent keeps going around:** stop it by hand. The second hook sends the agent back only once for each request.
