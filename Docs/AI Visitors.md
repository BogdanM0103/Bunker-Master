# AI Visitors

Part of [[Home]] · GDD §6.2 · related: [[Visitor fear meter]], [[Roles]], [[Act I walkthrough]], [[Concept]]

The visitors are fully AI controlled. The MVP uses a fixed set of **4 visitors**. Later the count is 3–6.

## Each visitor has
- **Search skill:** how fast they find clues and solve. The visitors' combined progress is the sum of their search skills, scaled by the [[Visitor fear meter]].
- **Perception:** a sight cone and a hearing radius. Visitors notice an [[Actor]] **only when the actor steps out of the dark into their view**. Noises are heard, so visitors react to them even when no actor is visible.
- **A role paper:** see [[Roles]].

Visitors have no fear of their own. Fear is the one shared [[Visitor fear meter]].

## Behaviors
Explore/Search, Pick up clue, Solve (at a puzzle spot), React to scare (scream, flinch, run), Regroup, Hide, Freeze, Move to next stage location, Follow light (see [[Lights]]).

**Transit-only areas:** in [[Unnamed room (north)]], [[Unnamed room (south)]] and the [[Dark zone]], visitors only move through, between two lit rooms. They never stop, search or solve there.

**Kept in the room:** at step 2 the visitors can't leave [[Starting room]] until all 4 paper pieces are found. Their NavMeshAgents skip the `StartingRoomExit` area on the doorway until then.

## Searching for papers
They use this wherever they look for paper pieces (steps 2 and 6).
- Each visitor wanders around the room on their own, always in a new random direction, with a short look around after each walk.
- At every stop there is a chance that they go **straight to a hiding place** nobody has taken yet, search it and find the piece. Otherwise they wander on.
- **The more scared they are, the lower that chance.** It is a calm chance of 40% times the search efficiency ([[Visitor fear meter]]): calm 40%, nervous 28%, scared 16%, terrified 6%. Fear also makes the search itself slower.
- Wandering adds nothing to the progress bar; only searching a hiding place does.
- They stay in the room while they search. The values are in `PaperSearchSettings`.

## The split
At step 22, after the Radio paper (step 21), the visitors split. The main visitors return to the Infirmary by step 26. The Communications visitor stays in Radio and is chased back to the Infirmary (steps 27–30). See [[Act I walkthrough]].

## Open
- **Archetypes:** not decided. Brave and Coward were placeholders and have been removed. The MVP needs 1–2.
