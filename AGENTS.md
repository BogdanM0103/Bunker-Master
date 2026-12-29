# AGENTS.md: working rules for the agents

Short brief for the agents in `.claude/agents/`. `CLAUDE.md` is the full game design document (GDD) and wins on any conflict. Workers don't load it (it is about 74 KB); the orchestrator puts what they need in the brief.

## The game
BunkerMaster: Unity 6000.6 (URP), C#, PC. You are the Game Master (GM) of a horror escape room. Four AI **visitors** solve one step after another while the GM sends **actors** to scare them. One shared fear meter slows the visitors' work. Capsules are fine for now.

## Folders
- `Assets/_Project/Scripts/`: `Core`, `Rooms`, `Story` (the visitors' side of each step), `Actions` (GM orders), `Actors`, `Visitors`, `Cameras`, `UI`, `Tests` (EditMode)
- `Assets/_Project/ScriptableObjects/Balancing/`: settings assets
- `Assets/_Project/Scenes/`: `Act1_Shelter` is the real level, `Sandbox_StepN` is one test scene per step
- `Docs/`: the design vault. Notes per step in `Docs/Steps/`, per room in `Docs/Rooms/`, runtime structure in `Docs/Architecture As Built.md`

## Code rules (GDD §9.1)
- Build the smallest thing that works. Plain code beats clever code. Nothing for later steps.
- Reuse first: `CharacterMotor`, `CharacterWalk`, `StageProgress`, `StageWork`, `PaperSearch`, `ActorCrew`, `RoomLights`, `KeyItem`.
- Tunable numbers go in a ScriptableObject settings asset. Never write to one at runtime.
- Things that happen are small structs on the `EventBus`. Subscribe in `OnEnable`, unsubscribe in `OnDisable`.
- Dependencies go one way: `Core` knows no game code; `Rooms`, `Visitors` and `Actors` use `Core`; `Actions` and `Story` build on those and don't reference each other; only `UI` reads everything, and it holds no rules.
- References come from `[SerializeField] private` fields, never `Find` or a static `Instance`.
- One class per file. `_camelCase` private fields, PascalCase types and methods, namespace = folder (`BunkerMaster.Story`), `[Tooltip]` on Inspector fields, a short `<summary>` on each class.
- A step starts on `StageStarted(N)`, publishes `StageCompleted(N)`, then `StageStarted(N + 1)`. Every walk has a timeout, so the game can't get stuck.
- Pure logic is plain C# with EditMode tests.
- Write "visitors", never "players" or "group".

## Scene names (GDD §9.2)
`Type_Room_Detail`: `Wall_StartingRoom_West`, `Prop_Infirmary_Meds`, `Marker_Infirmary_Table`, `Light_`, `Cam_`. No spaces or brackets.
In `Act1_Shelter` the level is turned: map north is +X, south -X, west +Z, east -Z. Sandboxes may differ, so measure first.

## Workflow
1. One step at a time, on its own branch (`step-N`). Never work in `main`.
2. Build in `Sandbox_StepN` first. `Act1_Shelter` belongs to the developer and is changed only on request.
3. "It compiles" is not "it works": tests, then Play mode, then look at the picture.
4. Undecided design is asked about or labelled as an assumption in the step note. Never silently decided.
5. Only the orchestrator changes scenes, assets or docs, and only it commits, when the developer has asked for that. Nobody pushes or merges unless asked.
6. There is one open Unity Editor, so one agent uses it at a time.
7. While the playtester runs a step, the orchestrator designs the next step and drafts its notes at the same time. New scripts stay out of `Assets/` until the playtest ends, because a changed script can make Unity recompile and spoil the run.

## Unity from the command line
Run from the project root. If `unity` isn't found: `export PATH="$PATH:$LOCALAPPDATA/Unity/bin"`.

    unity command editor status
    unity command editor set_auto_tick --enabled true
    unity command script recompile
    unity command script recompile_status          # repeat until completed or up_to_date
    unity command test run --mode editor
    unity command console get --level warn
    unity command scene list_open                  # check dirty before opening a scene or playing
    unity command editor.playmode start
    unity command editor.playmode stop
    unity command capture game_view --output-path <absolute path outside Assets>
    unity command script eval --file <file outside Assets>

- Connection errors during a recompile are normal. Exit code 2 = wrong arguments, 6 = the command failed.
- Never open a scene, play or quit while a scene has unsaved changes. Stop and report it.
- Always leave Play mode when you are done.

## Reports
Under 25 lines: result (pass, fail or blocked), what you did, exact errors with `file:line`, what was not checked. Never say something works if you did not see it work.
