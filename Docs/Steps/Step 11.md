---
type: step
step: 11
from: "[[First bathroom]]"
to: "[[Starting room]]"
through: "[[Unnamed room (north)]]"
rooms: ["[[First bathroom]]", "[[Unnamed room (north)]]", "[[Starting room]]"]
mvp: false
actors: []
papers: [Vault paper]
handoff: false
status: sandbox
---
# Step 11: First bathroom → Starting room

Part of [[Steps Overview]] · map: [[Act I level map]] · previous: [[Step 10]] · next: [[Step 12]]

## Summary
The chest key opens the vault. The vault paper gives the clock hour, which is also the gate code.

**Move:** [[First bathroom]] → [[Starting room]], through [[Unnamed room (north)]]

## Visitors
- They open the vault with the key from the chest.
- The vault paper tells them to move the arms of the analog clock to a specific hour so they can advance to [[Gates]].

## Actors and scares
- No actor is defined for this step yet.

## GM controls
- Nothing specific to this step.

## Lights and sound
- No scripted cue. If the GM cuts the Starting room lights, all the work pauses until they are back.

## Items and papers
| Item | Where | Purpose |
|---|---|---|
| Vault | Starting room, middle-left | Holds the vault paper |
| Vault paper | In the vault | Gives the hour for the clock ([[Papers]]) |
| Analog clock | North wall, right of the closet | Its arms are set to that hour; the hour is the padlock code at [[Step 14]] |

## How it ends
- **Ends when:** the clock is set to the hour from the vault paper.
- **Progress bar** (assumption): 35% for opening the vault, 30% for reading the paper, 35% for setting the clock.
- **Leads to:** [[Step 12]].

## Numbers
All of these are assumptions until the step is approved.

| What | Value | Where to change it |
|---|---|---|
| Opening the vault, reading, setting the clock | 8 s each when calm | `VaultStageSettings` |
| The hour | 4:15, so the padlock code would be 415 | `AnalogClock` in the scene |

## In Unity
- **Scene:** `Sandbox_Step11` only, with capsules. Not in `Act1_Shelter` yet.
- **Scripts:** `VaultStage`, `AnalogClock` (with `ClockTime` for the angles) and `ItemBox` for the vault.
- **Sandbox start:** a 2-second wait with 50 fear, visitors in First bathroom, one of them with the vault key, both actors in the GM room stand-in.
- **Tested in play (2026-12-29):** about 49 s, or 55 s with the lights cut once. While it is dark the hands and the bar stand still. The visitor stands beside the vault, or its door swings through them.
- **For `Act1_Shelter`:** `Cam_StartingRoom_01` shows neither the vault nor the front of the clock. The sandbox has a second camera in the south-east corner.
- **Left:** sounds, models, the visible text of the paper.

## Open questions
- What does setting the clock unlock on the way to Gates?
- Which actor, if any, scares the visitors here? As built there is none, so the GM can only cut the lights.
- The real hour, which is also the padlock code. 4:15 is a placeholder.
