# Exercise 7: The challenge

**Time:** 60 minutes: 45 to build, 15 to review together. In groups of three or four.  
**Copilot features:** your choice.

## The requirement

From the dispatch lead:

> Last week N100KH was booked on KH205 while it was still flying KH201. An aircraft can fly only one flight at a time, and it needs 30 minutes on the ground between two flights. The console must refuse a booking that breaks this.

That is all you get. How you work is up to you. Nobody gives you the steps this time.

## What you bring to the review

Every group answers five questions in two minutes, with evidence:

1. What was the intended behaviour?
2. What did Copilot change?
3. How did you verify that it is correct?
4. Which risks or uncertainties remain?
5. Would you approve this change?

## Ground rules

- One person drives, the others review. Switch at least once.
- Every answer in your review needs evidence: a test, the running app, or a line of code.
- Not finishing is fine. Not knowing what you built is not.

## Ask the dispatch lead

Write down your own questions first. Then open the answers.

<details>
<summary>What the dispatch lead says</summary>

- Exactly 30 minutes between landing and the next departure is allowed. 29 minutes is a conflict.
- It works in both directions. The new flight can be before or after a flight the aircraft is already on.
- The dispatcher sees which flight is in the way, with its times. The API answers `409 Conflict` with the same message.
- The rule applies to the Assign page and to the API.
- Existing assignments are never changed or removed.
- Out of scope: where the aircraft is, maintenance, crew, time zones, and changing flight times.
- In the starter data, N100KH flies KH201 from 14:00 to 15:00. KH205 departs at 14:30. KH206 departs at 15:30.

</details>

## If you are stuck

<details>
<summary>The loop you used all day</summary>

- **Understand.** What does the request not say? What does the code do today? (Exercises 1 and 3.)
- **Plan.** Write the request with acceptance criteria and a stop signal. Plan in a clean chat. (Exercise 3.)
- **Build.** Hand the plan to the agent in a new chat. (Exercises 2 and 3.)
- **Verify.** Read the diff, read the tests, try it in the app. Which old tests changed, and should they? (Exercises 2, 4 and 5.)
- **Learn.** What did the agent get wrong, and what would you write down for next time? (Exercise 6.)

</details>
