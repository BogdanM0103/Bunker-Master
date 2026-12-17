---
status: archived (applied in GDD v0.3, superseded by GDD v0.8; see [[Home]])
date: 2026-12-11
---

# Proposal: update CLAUDE.md (GDD v0.2 → v0.3) from the Act I attachments

## Context
You added three files to `Docs/Attachments/`:
- `Act I walkthrough.md`: steps 1–21 in detail, plus props, keys, actors, roles and open questions.
- `Act I level map.md`: 16 areas with connections, a 35-step route, and gaps to check in the blockout.
- `Act1.html`: an interactive version of the level map.

They replace the GDD's placeholder idea of "Room 1, 2, 3… in sequence". Act I is **16 areas with backtracking**, driven by a chain of puzzle **stages**.

Your decisions:
1. **Progress bar is per stage/objective**, not per room.
2. **Story handoffs (bucket key, barred-door paper, Tunnel key trade) need the GM to dispatch an actor.**
3. **The MVP slice is steps 1–7.**

## Edits to `C:\Users\BogdanWork\ShelterTheGame\CLAUDE.md`

**Header:** Version 0.3 · 2026-12-11.

**§0 Notes:** Act I details for steps 1–21 now exist in `Docs/Attachments/Act I walkthrough.md` and `Act I level map.md`, and the GDD summarizes them. Steps 22–35 still need to be written. Supporting notes live in `Docs/`, and the GDD wins if they conflict.

**§4 Setting:** replace "several rooms played in sequence" with the 16 areas: Welcome area, Starting room, Corridor, Unnamed room N/S, First/Second bathroom, Infirmary, Dark zone, Gates, Level 0, Bars, Screw, Tunnel, Radio, End. Note the west block loop, the descent through Gates/Level 0, the crawl Tunnel, and Radio → End as the exit.

**§5.1 Round loop:** redraw the diagram around **stages**. A stage is active, its bar fills, the stage completes, and the next stage unlocks (it may be in a room already visited). Completing the last stage means the visitors escape. Win/lose stays the same.

**§6.1 → "Stage progress bar":** same fill formula. The bar belongs to the active stage, finding a clue gives a jump, and the bar resets on stage completion. The HUD shows the stage name and its room.

**§6.2 Visitors:** add **roles** (each visitor gets a role paper): the Prospector must enter the Tunnel first, and the Communications visitor stays behind in Radio. Add **group split** (from step 22) and **guided by light** behavior.

**§6.3 Actors:** add a **Story handoffs** subsection. Some stages wait for the GM to dispatch an actor:
- bucket key (step 3)
- barred-door paper (step 16)
- Tunnel key-for-tag trade (step 18)

Anti-stall rule, with tunable values: while a handoff is pending, visitors lose patience and reputation drains. After a timeout, staff perform the handoff automatically with no scare bonus. A well-timed handoff counts as a scare (bucket drop = fear spike). Add **Chase** (shovel actor, steps 8–10) as a new action, and note that "Make noises" covers the staff-door banging (step 5).

**New §6.x Lights:** lights off at the start (step 1), light guidance (step 7, evacuation), lights-on state after the split. In the MVP these are scripted per stage, and darkness raises fear (dark zone next to Infirmary).

**§6.5 Rooms and puzzles (rewrite):**
- the area connections table, condensed
- a stage table for steps 1–21 (location, clue or puzzle, what it unlocks, actor beat)
- a key items list: paper pieces ×2 sets, lever/3Z, bucket key, meds + hospital table, plastic tag, chest, vault, gate code, screwing device, panel, Tunnel key, Radio paper, role papers
- "steps 22–35: route only, TBD"

**§9 Structure:** add `ScriptableObjects/Stages/` (StageDefinition: room, clues, unlocks, handoff, base rate). Change `Scripts/Rooms/` to RoomController, StageController, StageProgressBar, ClueItem, PuzzleSpot, LockedDoor, KeyItem, and add `Scripts/Story/` (HandoffRequest, LightCues).

**§10 Scope:**
- MVP: change "Room 1 fully implemented" to **steps 1–7** (papers → lever → bucket key → Corridor → Infirmary meds + alarm → tag), with the bucket handoff dispatched by the GM.
- Stretch: steps 8–21 (Chase action, Widow, Gates → Tunnel → Radio), then 22–35.

**§11 Milestones:**
- Week 1 note: walkthrough and level map done.
- Week 3: add the blockout gaps from the level map: bucket hole between the bathrooms, the Bars/Radio boundary, the Tunnel running off the plan.
- Week 5: "Stage system + steps 1–2".
- Week 8 prototype: steps 1–7.

**§13 Risks:** add "Backtracking route confuses players → HUD shows current stage and room, light guidance" and "GM stalls handoffs → anti-stall timeout".

**§14 Open questions:**
- Replace "details of every room" with the walkthrough's open questions: 3Z, the step 7 paper, the Widow and vault paper, the gate code location, the closet and admin room location, steps 22–35.
- Add: anti-stall timeout values.

Everything else stays unchanged: pitch, pillars, controls, tech showcase, art. No commit.

## Verification
- Reread CLAUDE.md. Every step 1–21 fact matches the walkthrough, and no section still says "Room 1 … next room" in a linear sense.
- The §10 MVP, §11 Week 8 and `Docs/Roadmap.md` agree on steps 1–7. The roadmap isn't edited unless you ask, but I'll mention the mismatch.
