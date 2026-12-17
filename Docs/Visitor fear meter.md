# Visitor fear meter

Part of [[Home]] · GDD §6.1, §6.2 · related: [[AI Visitors]], [[Actor]], [[Lights]], [[Concept]]

- The **only fear meter in the game**. There is no per-visitor fear: the visitors share one meter. It is the visitors' emotional state (the AI's emotional state).
- **Fills from:** jumpscares and other [[Actor]] actions, noises (heard even when no actor is visible), well-timed [[Story handoffs]], and darkness (see [[Lights]]).
- **Drains** when the actors stop scaring.
- **Drives the stage progress bar:** calm visitors fill it at full speed, terrified visitors barely move it.
- **Forfeit:** the longer the visitors stay scared, the higher the chance they give up and go home. A forfeit ends the game on a **"You win" screen**.
- Shown in the HUD's top bar. There is no per-visitor fear display.

## States

| Fear | State | Behavior |
|---|---|---|
| 0–25 | Calm | Searches efficiently, bar fills fast |
| 25–50 | Nervous | Looks around more, searches slower |
| 50–75 | Scared | Sticks together, hesitates, drops found items |
| 75–100 | Terrified | Freezes, hides in a corner or runs around; almost no progress |

## Open
- Numbers are deferred on purpose: fill per scare, drain rate, forfeit chance curve.
- How archetypes change the fear gain (archetypes are undecided; see [[AI Visitors]]).
