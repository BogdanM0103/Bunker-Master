---
type: step
step: 12
from: "[[Starting room]]"
to: "[[Corridor]]"
through:
rooms: ["[[Starting room]]", "[[Corridor]]"]
mvp: false
actors: [gate actor]
papers: []
handoff: false
status: sandbox
---
# Step 12: Starting room → Corridor

Part of [[Steps Overview]] · map: [[Act I level map]] · previous: [[Step 11]] · next: [[Step 13]]

## Summary
The visitors set off for Gates while an actor takes his place in Level 0.

**Move:** [[Starting room]] → [[Corridor]]

## Visitors
- They leave Starting room for Corridor, on the way to Gates.

## Actors and scares
- The gate actor leaves the [[GM room]] the back way (End, Radio, Bars) and waits in [[Level 0]].

## GM controls
- Nothing specific to this step.

## Lights and sound
- No scripted cue.

## Items and papers
- None.

## How it ends
- **Ends when:** the visitors are in Corridor.
- **Progress bar:** none, like [[Step 04]] (assumption).
- **Leads to:** [[Step 13]].

## Numbers
- None of its own. Everyone walks at their normal speed.

## In Unity
- **Scene:** `Sandbox_Step12` only, with capsules. Not in `Act1_Shelter` yet.
- **Scripts:** no new ones. `MoveOnStage` walks the visitors, `ActorsTakePlaces` sends the gate actor.
- **Sandbox start:** a 2-second wait with 45 fear, visitors in Starting room with the clock set, actors in a stand-in GM room.
- **Stand-in:** the sandbox has no End, Radio, Bars or Level 0, so a bare floor strip next to the rooms stands for the back way.
- **Tested in play (2026-12-29):** the visitors take about 10 s, and the gate actor reaches Level 0 about 22 s after the start.
- **For `Act1_Shelter`:** the real back way is much longer, about a minute, so he may arrive after the visitors reach Gates.
- **Known fault:** a visitor can end up facing the wrong way. `CharacterWalk` turns them while they still have up to 0.25 m to walk, and the walking turns them again. Every step shares this code.
- **Left:** sounds, models.

## Open questions
- Which character is the gate actor? See [[Characters]]. As built it is any actor who is resting in the GM room.
- Does he leave by himself (as built), or on the GM's order?
- If Constantin closed the padlock at [[Step 06]], can he still get from Level 0 to the dark zone at [[Step 14]]?
