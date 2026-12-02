# Exercise 3: Plan a feature

**Time:** 35 minutes, in pairs  
**Copilot features:** Plan and Agent. Start a new chat for every step.

A dispatcher sent this request:

> Don't let dispatchers overload a flight.

It is short, and it is not enough. In this exercise you find out what is missing, give Copilot the context it needs, and compare what it does with and without it.

## 1. Plan the request as it is (5 minutes)

Start a new chat and type `/plan` followed by the request, word for word. Do not start the implementation.

Read the plan and write down:

- What does Copilot think "overload" means?
- What does it want to add or change that nobody asked for?

Keep this chat. You compare it later.

## 2. Find what is missing (5 minutes)

Without Copilot, write down at least five questions the request does not answer.

Then open the dispatcher's answers:

<details>
<summary>What the dispatcher meant</summary>

- A flight is **overloaded** when more than one aircraft is assigned to it. Every flight is flown by exactly one aircraft.
- Seats and passengers are not part of this system. Bookings live somewhere else. Do not add them.
- An assignment to a flight that already has an aircraft is refused.
- On the Assign page the dispatcher sees, for example: "Flight KH201 already has an aircraft: N100KH."
- The API answers `409 Conflict`.
- To change the aircraft of a flight, unassign first. There is no replace.
- Flights that already have more than one aircraft stay as they are.
- One aircraft can still be assigned to several flights. That is a different request.

</details>

How many of these did your questions cover? How many did Copilot guess right in step 1?

## 3. Write a better request (8 minutes)

Write the request again, in a new file `docs/specs/one-aircraft-per-flight/request.md`. Keep it under one page. Include:

- **The goal** in one sentence.
- **The rule**, with what "overloaded" means here.
- **Acceptance criteria**: what you will check when it is done.
- **Out of scope**: what must not be added.
- **Where to look**: assignments are created in `AssignmentService`. Two existing tests describe the old behaviour and have to change with the rule.
- **When to stop**: when the unit and integration tests pass. No commit.

As little as possible, as much as required.

## 4. Plan again in a clean chat (5 minutes)

Start a new chat, type `/plan`, and add your `request.md` as context.

Compare the two plans:

- Which sentence in your request changed the plan?
- Is there anything in your request that made no difference?

Save the new plan as `docs/specs/one-aircraft-per-flight/plan.md`. Use the save option of the plan, or copy it into a new file.

## 5. Build from the plan (8 minutes)

Start a new chat, select **Agent**, and hand over the plan:

> Implement the plan in docs/specs/one-aircraft-per-flight/plan.md.

The plan is the handoff. The chat with all the planning stays behind.

Review and verify, like in exercise 2:

- Read the changes. Which existing tests changed, and do you agree?
- In the app, assign an aircraft to a flight that already has one. It is refused with the message.
- Assign an aircraft to a flight that has none. It still works.
- Run the tests yourself:

```bash
dotnet test tests/FlightDispatch.UnitTests
dotnet test tests/FlightDispatch.IntegrationTests
```

## You are done when

- Your acceptance criteria are met, and you checked them yourself.
- The unit and integration tests pass.
- For every wrong guess in the first plan, you can point at the sentence in your request that prevented it.

## Reflect

- Which information changed the result?
- What context was unnecessary?
