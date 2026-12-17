# Act I – Adăpostul (Overview)

Part of [[Home]] · GDD §4, §6.5 · step by step: [[Act I walkthrough]] · map: [[Act I level map]] ([[Act I level map.html|interactive]])

Act I is **not a straight line of rooms**. It is 16 areas, plus the [[GM room]], that the [[AI Visitors]] cross back and forth, driven by a chain of 35 puzzle **stages** (steps).

## Rooms
Every room has its own note in the same format (see `Templates/Room.md`). The frontmatter holds zone, lighting, MVP flag, steps, connections, props and characters, so the rooms can be compared or queried (for example with the Dataview plugin).

| Zone | Rooms |
|---|---|
| North | [[Welcome area]], [[End]] |
| West block | [[Starting room]], [[Corridor]], [[Unnamed room (north)]], [[First bathroom]], [[Second bathroom]], [[Unnamed room (south)]], [[Infirmary]] |
| Middle | [[Dark zone]], [[Gates]], [[Level 0]], [[GM room]] (staff only) |
| East hall | [[Bars]], [[Radio]], [[Screw]] |
| Tunnel | [[Tunnel]] |

Connections are also drawn in [[Act I level map]].

**Transit-only areas:** [[Unnamed room (north)]], [[Unnamed room (south)]] and the [[Dark zone]]. Visitors only pass through them, between two lit rooms. They never stay or search for clues there. Actors can still hide and scare there.

## Story / flow of Act I
- **Steps 1–7 (the MVP):** a blindfolded entry into Starting room, the 4 paper pieces and the lever (3Z), the bucket key ([[Story handoffs]]), into the Infirmary, the meds puzzle and the GM's alarm, then the plastic tag in Second bathroom.
- **Steps 8–11:** [[Characters#Constantin|Constantin]] chases the visitors back through the west block. The chest, and the vault paper about the analog clock, whose hour opens the gate (see [[Papers]]).
- **Steps 12–21:** down through the dark zone, Gates and Level 0 to Bars and Screw, a crawl through the Tunnel and back, then up to Radio.
- **Steps 22–35 (on hold, not designed yet):** the visitors split, the Communications visitor is chased back (see [[Roles]]), then the evacuation is guided by light (see [[Lights]]) to End.

## Scenario buttons and room controls
- **Infirmary:** "Send Clown" (either clown, see [[Characters]]); he waits in the dark until ordered. Once he is there: basic scare (repeatable). Any actor in the Infirmary when the visitors arrive can push the wheelchair (one-shot). See [[Actor]].
- **Staff door to Welcome area (step 5):** scripted bangs, no actor.
- **Starting room door (step 2) and gate to Level 0 (step 14):** bangs done by an actor.
- **Lights:** any light, at any time (see [[Lights]]).

## Floor plan
See [[Act I level map]] and the interactive [[Act I level map.html]].

## GM room
See [[GM room]]. It sits in the middle of the facility, shares walls with most areas, and its only door leads to Welcome area.

## Rooms by step (quick index)
- **MVP, steps 1–7:** [[Welcome area]] → [[Starting room]] → [[Unnamed room (north)]] → [[First bathroom]] → [[Starting room]] → [[Corridor]] → [[Infirmary]] → [[Unnamed room (south)]] → [[Second bathroom]] → [[Infirmary]]
- **Steps 8–13:** [[Corridor]], [[Starting room]], [[First bathroom]], [[Starting room]], [[Corridor]], [[Infirmary]]
- **Steps 14–21:** [[Dark zone]] → [[Gates]] → [[Level 0]] → [[Bars]] → [[Screw]] → [[Tunnel]] → [[Screw]] → [[Bars]] → [[Radio]]
- **Steps 22–35:** back to the [[Infirmary]], the chase from [[Radio]], then the evacuation to [[End]]

## Dataview query (optional)
If the Dataview plugin is installed, this table lists every room:

```dataview
TABLE zone, lighting, mvp, steps, connects
FROM "Rooms"
WHERE type = "room"
SORT zone ASC
```
