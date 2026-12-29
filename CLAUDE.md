# BunkerMaster — Game Design Document

> Formerly ShelterTheGame. Course: **Advanced 3D Game Project**, UPT Game Development Master's.
> Engine: **Unity (URP)** · Platform: **PC first, mobile later** · Genre: **Reverse-horror management**
> Version 0.45 · 2026-12-29

---

## 0. Notes

- The game is based on **Shelter Escape House** (Timișoara), a horror escape room in a former anti-aircraft bunker. The developer works there and has the owner's approval to use the venue as the basis for the game.
- The game may use the real rooms, story and puzzles where useful.
- **Act I details for steps 1–21** (route, actor beats and names) are in `Docs/Attachments/Act I level map.html` and `Docs/Attachments/Act I walkthrough.md`; section 6.5 summarizes them. **Steps 22–35** have a route and light cues in the level map, but no actor beats yet.
- Supporting notes live in the Obsidian vault in `Docs/`. If they conflict with this file, this file wins. Start at `Docs/Home.md`, which maps the vault:
  - one note per room in `Docs/Rooms/`, all in the same format (`Docs/Templates/Room.md`), with frontmatter that can be queried;
  - one note per step in `Docs/Steps/`, all in the same format (`Docs/Templates/Step.md`), listed with their status in `Docs/Steps/Steps Overview.md`;
  - `Docs/Papers.md` for the clue chain;
  - one note per system: `Visitor fear meter`, `AI Visitors`, `Roles`, `Actor`, `Characters`, `Story handoffs`, `Lights`;
  - `Docs/Roadmap.md` for the week-by-week checklist.
  When a decision here changes, update the matching vault notes too.

### 0.1 How Claude should work on this project

The developer decides what the game is. Claude makes it work, proves it, and keeps it simple enough for the developer to explain to the professor.

- **Design first.** Read the GDD, the step note and the room note before coding. If something is undecided, ask, or label it as an assumption.
- **Build the smallest version that can be watched.** Capsules first, no systems for later steps.
- **Plain code beats clever code.** Tunable numbers go in settings assets.
- **"It compiles" is not "it works".** Run it in Play mode and look at the picture before reporting. Say what was not tested.
- **The scene belongs to the developer.** Look before changing it, make small changes, and never overwrite unsaved work.
- **Work on a branch, one step at a time.** Never implement in `main`. Commit and push only when asked.
- **Sandbox scene first, then the real level.** Build each step in its own scene (`Sandbox_StepN`), isolated from the rest of the game. Once it works there as intended, implement it in `Act1_Shelter` and test it again in Play mode.
- **Keep the GDD, the vault and the game in agreement.**
- **Protect the deadline.** Steps 1–7 playable comes before polish and extra ideas.
- **Agent team:** `AGENTS.md` holds the short working rules for the agents in `.claude/agents/`: an Opus orchestrator, and cheaper agents that write and test the code. Start the team with `claude --agent orchestrator`.

---

## 1. One-line pitch

You are the **Game Master** of a horror escape room in an old bunker. Watch the visitors on CCTV and send costumed actors to scare them, slowing them down so they never finish the escape room.

## 2. Concept

Most horror games put you in the victim's shoes. This one flips it: you sit in the GM room. AI visitors enter the bunker and try to complete each stage and escape. A game lasts **about 5–10 real minutes**. Your job as GM is to **stop them from escaping before the time runs out**.

Visitors who are calm search fast and solve fast. Visitors who are scared search slowly, fumble, and lose time. So fear is your weapon: the scarier you are, the slower they progress. But your actors have limited stamina, so you have to choose when and how to scare.

*Later:* between rounds the game will play like a **tycoon** (money, shop, training). Not in the current scope; see §5.2.

## 3. Pillars

1. **You are the puppet master.** Information (cameras, fear levels, progress bar) plus timing equals power.
2. **Fear slows them down.** Every scare has a visible effect on the stage progress bar.
3. **Your crew is human.** Actors get tired, go on break, and come back. Managing rotation is the core skill.
4. **Spooky-cute, not gory.** Stylized low-poly / cartoon look. Funny and creepy at the same time.

## 4. Setting and scope

The game currently covers **only Act I: "Adăpostul" (The Shelter)** of Shelter Escape House: the visitors arrive after the last radio transmission of a lost team and must find their way out of the bunker.

Act I is **not a straight line of rooms**. It is 16 areas (plus the GM room, which visitors never enter) that the visitors cross back and forth, driven by a chain of puzzle **stages** (see 6.5):

- **Areas:** Welcome area, Starting room, Corridor, Unnamed room (north), Unnamed room (south), First bathroom, Second bathroom, Infirmary, Dark zone, Gates, Level 0, Bars, Screw, Tunnel, Radio, End.
- **Shape of the route:** a loop of puzzles and chases in the west block (Starting room, Corridor, unnamed rooms, bathrooms, Infirmary), then down through the Dark zone, Gates and Level 0 to Bars and Screw, a crawl through the Tunnel and back, then up to Radio, where the visitors split. The exit is Radio → End.

Later acts ("Bucla", "Disperarea") are not part of this design yet.

Visual direction: chunky low-poly concrete, flickering warm lights, green CCTV tint, exaggerated character proportions, bright readable UI icons. Think "cozy creepy".

---

## 5. Core gameplay loop

### 5.1 One game (5–10 minutes)

```
 Visitors are led into Starting room → Stage 1 is active
        │
        ▼
 ┌───────────────────────────────────────────┐
 │ Visitors work on the active stage         │◀──────────┐
 │ (e.g. Stage 2: find 4 paper pieces that   │           │
 │  form 1 paper → pull the lever)           │           │
 │                                           │           │
 │ Stage progress bar fills over time        │           │
 │   calm visitors  → fills faster           │           │
 │   scared visitors → fills slower          │           │
 │                                           │           │
 │ GM watches CCTV, sends actors to scare    │           │
 │ and to perform story handoffs             │           │
 └───────────────────┬───────────────────────┘           │
                     │ bar full                          │
                     ▼                                   │
     Stage complete → next stage unlocks       ──────────┘
     (may be in a room already visited),
     progress bar resets to 0

 Last stage complete before the timer ends → visitors ESCAPE (GM loses the game)
 Timer runs out first                       → visitors are STOPPED (GM wins the game)
 Visitor fear drives them to FORFEIT          → game ends on a "You win" screen
```

### 5.2 Between rounds (tycoon layer) — later

```
 Round results ──▶ Money & reputation ──▶ Shop: hire / train actors,
       ▲                                  buy costumes, props, cameras
       └──────────────── next visitors ◀────┘
```

---

## 6. Mechanics

### 6.1 Stage progress bar

- Act I is a chain of **stages** (puzzle objectives, see 6.5). Only one stage is active at a time, and the **progress bar belongs to the active stage**, not to a room.
- The bar goes from 0 to 100%. It fills continuously while visitors work on the stage: searching for clues, finding items, solving the stage's puzzle.
- **Fill speed depends on the visitor fear meter** (see below). Calm visitors fill it at full speed; terrified visitors barely move it. Finding a key clue (e.g. a paper piece) gives a small jump.
- When it reaches 100%, the stage is complete: the next stage unlocks (it may be in a room the visitors already visited) and the bar **empties and starts over**.
- Clear on-screen display: stage name and the room it is in, bar, current fill speed (arrow up/down), and the game timer.

Example fill rule (tunable in ScriptableObjects):

```
fillPerSecond = baseRate × searchEfficiency(visitorFear) × skillModifier
searchEfficiency: fear 0–25 → 100%, 25–50 → 70%, 50–75 → 40%, 75–100 → 15%
```

#### Visitor fear meter

- The **only fear meter in the game**. There is no per-visitor fear: the visitors share one meter. This meter is the visitors' emotional state.
- Jumpscares and actor actions fill it. It drains when the actors stop scaring.
- It sets the stage fill speed (above) and the chance of a forfeit.
- **Forfeit:** the longer the visitors stay scared, the higher the chance they give up and go home. A forfeit ends the game on a **"You win" screen**.
- Tuning values (fill per scare, drain rate, forfeit chance curve) are open; see §14.

### 6.2 Visitors (AI)

Visitors are fully AI controlled. Each visitor has:

- **Search skill** (how fast they find clues and solve).
- **Perception** (sight cone + hearing radius; decides what scares they notice). Visitors notice **actors only when an actor steps out of the dark into their view**. Noises are heard, so visitors react to them even when no actor is visible.

**Visitor fear states** (the visitor fear meter, §6.1; visitors have no fear of their own):

| Fear | State | Behavior |
|---|---|---|
| 0–25 | Calm | Searches efficiently, bar fills fast. |
| 25–50 | Nervous | Looks around more, searches slower. |
| 50–75 | Scared | Sticks together, hesitates, drops found items. |
| 75–100 | Terrified | Freezes, hides in a corner or runs around; almost no progress. |

The combined progress of the visitors is the sum of each visitor's search skill, scaled by the visitor fear meter.

**Archetypes:** not decided yet. The MVP needs 1–2. How an archetype changes the visitor fear gain is open; see §14.

**Visitor count:** the MVP uses a fixed set of **4** visitors. Later the count is **3–6**, with bigger counts arriving as reputation grows. The minimum of 3 keeps enough visitors after the split, when the Communications visitor stays in Radio. (The real venue takes groups of 2–6 visitors for Act I.)

**Roles:** each visitor gets a paper with a role. Four roles:

- **Prospector:** must enter the Tunnel first, or the tunnel lights stay off (step 17).
- **Communications:** stays behind in Radio when the rest of the visitors leave (step 21).
- **Medical department:** role papers only so far; no effect defined yet.
- **Investigation department:** role papers only so far; no effect defined yet.

**Visitor split:** the visitors split at step 22, after the Radio paper at step 21. The main visitors return to Infirmary by step 26. The Communications visitor stays in Radio and is chased back to Infirmary (steps 27–30).

**AI behaviors:** Explore/Search, Pick up clue, Solve (at a puzzle spot), React to scare (scream, flinch, run), Regroup, Hide, Freeze, Move to next stage location, Follow light (guided by light, see 6.8). In the transit-only areas (the two unnamed rooms and the Dark zone, §6.5) visitors only move through; they never search, solve or stop there.

**Searching for papers.** They use this wherever they look for paper pieces (steps 2 and 6).
- Each visitor wanders around the room on their own, always in a new random direction, with a short look around after each walk.
- At every stop there is a chance that they go **straight to a hiding place** nobody has taken yet, search it and find the piece. Otherwise they wander on.
- **The more scared they are, the lower that chance.** It is a calm chance of 40% times the search efficiency (§6.1): calm 40%, nervous 28%, scared 16%, terrified 6%. Fear also makes the search itself slower.
- Wandering adds nothing to the progress bar; only searching a hiding place does.
- They stay in the room while they search. The values are in `PaperSearchSettings`.

### 6.3 Actors (your crew)

Actors are staff dressed up as monsters. You select an actor, choose an action, and tap a target (visitor, spot, or object). Actors move with NavMesh pathfinding through hidden service corridors and the rooms.

**Actions:**

| Action | What happens | Effect |
|---|---|---|
| **Closet jump-out** | Actor hides in a closet/hiding spot, then jumps out when a visitor is close | Big visitor fear spike when nearby visitors notice it |
| **Jumpscare approach** | Actor sneaks up to a visitor and appears right in front of them | Big visitor fear spike; a smaller spike if other visitors see it |
| **Grab & abduct** | Grabs one visitor by the leg, drags them into a dark area, holds them, then releases them | That visitor stops contributing for a while; the visitor fear rises sharply |
| **Steal shoes** | Variant of grab: steals the visitor's shoes while grabbing | Visitor moves slower for the rest of the game |
| **Throw object** | Throws a prop toward the visitors from out of sight | Medium visitor fear, can interrupt someone solving |
| **Make noises** | Knocking, scratching, footsteps, growls from behind a wall, or banging on a door (the Starting room door at step 2, the gate at step 14). The staff door bangs at step 5 are scripted and need no actor. | Small visitor fear over time, can pull visitors away from clues |
| **Chase** | Constantin, the zombie general with a shovel, chases the visitors from room to room (steps 8–10) | Steady visitor fear while chased; the visitors run instead of searching |

Each action has a **stamina cost**, a **cooldown**, and works best under certain conditions (dark room, visitor alone, visitor not looking).

**Named characters.** Only Constantin has a defined role. The others are placed in the scenario actions below.

- **Constantin**, the zombie general with a shovel and an ice axe. He appears only where described: steps 6–10 (the closed padlock, the chase and the ice axe swing).
- **Two clowns**, one demonic and one blind in one eye. Either clown can be sent to the Infirmary.
- **Hooded figure**, a shadowy figure with a hood and a white mask with no expression. Appearances beyond the wheelchair push are not decided.

**Sending actors ahead.** The game runs faster than the real escape room, so the GM can send actors ahead to wait near their next beat. Otherwise the bucket actor would almost always be late.
- **Dark zone:** from the start of the game, so also during step 1.
- **Infirmary:** at any time after step 1.
- **Route:** from the GM room he takes the back way: Welcome area, End, Radio, Bars, Level 0, Gates, dark zone, and on to the Infirmary if he was sent there. He never uses Corridor for this. It takes about a minute.
- An actor who is waiting, or still walking there, can take any other order. From either place he can go on to the bucket (step 3).
- The step 1 actor can't be sent until he is back in the GM room, so during step 1 it is the second actor who goes.
- This is the rule for now. It can change once the pace of the game is tuned.

**Scenario actions.** Some actions are offered only in a specific room or stage. Their buttons are defined as data on the room or stage definition, and they appear only while that scenario is active. The clown in the Infirmary is the first example.

**Clown lifecycle** (in the MVP; either clown, see Named characters):
1. **Send Clown.** The GM presses the button. The clown pathfinds from the GM room to the Infirmary and stays there.
2. **Waiting.** In the Infirmary the clown stays in the dark and does nothing. He doesn't interact with the visitors until the GM gives an order.
3. **Orders.** On arrival, the action buttons that need the clown in the Infirmary appear. Two kinds:
   - **Basic scare (repeatable):** a random pick from a weighted table: a jump scare (fear spike on the visitors), a shoe steal (the StealShoes effect, chance-based and not required for progress), or a trip and fall (a mistake, no fear applied). Each use costs stamina and triggers the cooldown.
   - **One-shot actions:** an order that happens once, after which its button disappears for good. The wheelchair push at step 5 is also a one-shot, but it belongs to an actor waiting in the dark zone.
4. **Idle timeout.** If the clown waits too long with no order, he walks back to the GM room. He can't be sent to the Infirmary again until he is back in the GM room and his stamina is full.
5. **Exhaustion.** Each basic scare costs stamina. When stamina hits 0, the clown finishes the action he is doing, then walks back to the GM room on his own (§6.4). Like the idle timeout, he can't be sent out again until his stamina is full. One-shot actions still count as actions, so a one-shot that empties his stamina also ends his shift.
6. **Rushed visit.** If the visitors finish the room before the clown has arrived, he turns back to the GM room without acting. This is a deliberate penalty: the GM sent the actor too late, and the walk back disrupts the GM's next orders.

Walk times, the idle timeout, stamina costs and cooldowns for scenario actions are tunable (see §14).

**Room controls.** Each room has its own small control set on its CCTV feed (§6.6). A control appears only while its room is in use, and its rules are data on the room definition. There are two kinds, inspired by the room-specific controls of FNAF Ultimate Custom Night and the music box in FNAF 2:
- **One-shot buttons** (scenario buttons, such as "Actor pushes wheelchair"): the action happens once, then the button is gone for good.
- **Tended controls** (the music box) — *later*: a meter drains while the control's condition holds, and the GM taps to top it up. If the meter empties, a consequence fires. Unlike FNAF, the GM is the cause of the fear here, so a tended control keeps something of the GM's own in line rather than calming an enemy. Example: **actor nerves.** An actor waiting in a closet or dark corner gets nervous over time. The GM tops up the meter from the feed. If it empties, the actor breaks cover early and the visitors notice.

The GM's attention is split across rooms, so the room you aren't watching is the one that can go wrong.

**Active cap:** only a limited number of actors can be in the bunker at once. The cap starts at **2**, and you start with **3 hired** actors; the rest wait in the GM room. An actor doing a story handoff (below) uses an active slot. The cap can be raised in the shop (later, see 6.7). (The real venue runs Act I with 1–2 actors on shift.)

#### Story handoffs

Some stages can only be completed when the GM **dispatches an actor** to hand something over:

| Step | Handoff | Where |
|---|---|---|
| 3 | Lower the bucket with the key to the door between Starting room and Corridor | Actor in Second bathroom, through the hole in the wall to First bathroom |
| 16 | Hand over the paper about the screwing device, the tunnel light and the Prospector going first | Actor behind the barred door between Bars and Radio |
| 18 | Trade the Tunnel key for the plastic tag from Second bathroom | Actor near the end of the Tunnel |

- A well-timed handoff also counts as a scare (e.g. the bucket drop usually gives a visitor fear spike as visitors enter First bathroom). If the bucket actor arrives late, he still lowers the bucket, but the scare is weak or fails completely.
- **Anti-stall rule** — *later* (values tunable): while a handoff is pending, visitors lose patience and **reputation drains**. After a timeout, staff perform the handoff automatically, with no scare bonus. This stops the GM from winning by never handing anything over. Step 3 already has a simple version in the MVP: the bucket comes down by itself, with no reputation drain (§6.5).

### 6.4 Stamina and the GM room

**GM room:** the one room where the GM sits. It is a square in the middle of the facility, and its only door is the staff door to Welcome area. Visitors never enter it. It shares walls with Welcome area, Corridor, Infirmary, the dark zone, Gates, Radio and Bars, so actors can reach most of the bunker from it. It holds the CCTV control panel and the break area where actors rest. Older notes call it the control room, the break room or the admin room; they all mean the GM room.

- Every action uses stamina. Bigger actions (grab, jumpscare) cost more.
- As stamina drops, the actor gets slower and their scares get weaker.
- At 0 stamina the actor **leaves the room on their own and walks back to the GM room**.
- In the GM room's break area they recover by doing idle activities: **drinking soda, smoking a cigarette, scrolling on their phone**, etc. (animated, visible from the GM's camera).
- You can also send an actor on break early. A recovered actor is ready to be sent back in.
- Since you can't keep everyone active at once, **rotating your crew** is the main strategic layer during a game.
- Because the active cap is below the crew size, someone is always resting, so rotation never stops.

### 6.5 Rooms and puzzles (Act I)

Full detail: `Docs/Attachments/Act I walkthrough.md`, `Docs/Attachments/Act I level map.md` (interactive: `Act I level map.html`), `Docs/Papers.md`, one note per room in `Docs/Rooms/`, and one note per step in `Docs/Steps/`.

**What connects to what:**

| Room | Opens to |
|---|---|
| GM room | Welcome area (staff door, its only door; closed to visitors) |
| Welcome area | Corridor (staff door, closed during the game), End, GM room (staff door, closed to visitors) |
| Starting room | Corridor, Unnamed room (north) |
| Corridor | Welcome area (staff door, closed during the game), Starting room, Infirmary |
| Unnamed room (north) | Starting room, First bathroom |
| First bathroom | Unnamed room (north), Second bathroom (bucket hole only) |
| Second bathroom | Unnamed room (south), First bathroom (bucket hole only) |
| Unnamed room (south) | Second bathroom, Infirmary |
| Infirmary | Corridor, Dark zone, Unnamed room (south) |
| Dark zone | Infirmary, Gates |
| Gates | Dark zone, Level 0 |
| Level 0 | Gates, Bars |
| Bars | Radio, Level 0, Screw |
| Screw | Bars, Tunnel (crawl opening) |
| Tunnel | Screw (crawl opening) |
| Radio | Bars, End |
| End | Radio, Welcome area |

**Transit-only areas.** Unnamed room (north), Unnamed room (south) and the Dark zone are for **transit only**. Visitors may only pass through them, between two lit rooms. They never stay there and never search for clues there, so no clue items or puzzle spots go in them. Actors may still wait, hide and scare there.

**Stages (steps 1–21).** Each step is one move from one room to the next. The actor beats and actor names come from the Act I level map (HTML, v. 2026-12-17).

| Step | Move | What happens | Actor beat |
|---|---|---|---|
| 1 | Welcome area → Starting room | The blindfolded visitors walk in single file through the staff door and Corridor into Starting room and line up against the bottom wall. | An actor walks in with them, locks himself in and locks the door between Starting room and Corridor. After a speaker countdown he scares them under a strobe, then slips into the **closet in the top-left corner of Starting room** in the dark and goes back to the GM room. See "Step 1 in detail" below. |
| 2 | Starting room → First bathroom | Find 4 paper pieces that form one paper. It tells them to pull a lever on the right wall of Starting room, near the bottom-right corner, which unlocks the door from Corridor to Infirmary (3Z), and then to go to First bathroom. | The step 1 actor follows a hidden passage around Welcome area and re-enters the GM room through the staff door. On the GM's order, any free actor goes to the Corridor side of the Starting room door and **bangs on it**. This bang must be done by an actor. A second actor goes from the GM room to Second bathroom, ready for step 3, for now by the short way (Welcome area, Corridor, Infirmary, unnamed room south). The GM can send him ahead to wait (see "Sending actors ahead", §6.3). |
| 3 | First bathroom → Starting room | The bucket holds the key to the door between Starting room and Corridor. | **Handoff:** when the GM presses the button, the bucket actor in Second bathroom lowers a bucket through the hole in the wall, which usually scares the visitors as they enter First bathroom. Once it is down, he goes back through the unnamed room and Infirmary to the **dark zone**. |
| 4 | Starting room → Corridor | The door is unlocked with the bucket key at the end of step 3 and stays open. The visitors walk together through the lit Corridor to the 3Z door. No progress bar of its own. | The bucket actor waits in the dark zone. An actor still at the door when it opens is caught: a small scare, and he goes back to the GM room. |
| 5 | Corridor → Infirmary | The lever pulled at step 2 has unlocked 3Z, so they can walk into Infirmary. | Scripted bangs on the staff door to Welcome area scare them (no actor). When they reach the middle of Infirmary, **any actor who is already waiting in the dark zone can push a wheelchair** out of the dark at them. Other actors come to Infirmary from the GM room the back way (see "Sending actors ahead", §6.3). Actors in the dark zone can also move into the unnamed room south, watch from there and jump at visitors at will. |
| 6 | Infirmary → Second bathroom (through the unnamed room) | Another 4 paper pieces, searched for as in §6.2, form a paper: find meds in Infirmary, place them on the hospital table (center-left) and retreat to 3Z. Then **the GM sounds an alarm** and they can retreat to Second bathroom. | **Constantin**, the zombie general with a shovel, walks from the GM room through Welcome area and Corridor to the dark zone and waits. If he has time, he first **closes the padlock** on the gate to Level 0. Other actors leave the GM room with him once the visitors reach Second bathroom and hide in Starting room. |
| 7 | Second bathroom → Infirmary (through the unnamed room) | Find a plastic tag in a bucket (top-left corner) and a paper that sends them back to First bathroom. Light guides them back to Infirmary. | Constantin waits in the dark zone. The other actors hide in Starting room. |
| 8 | Infirmary → Corridor | | **On the GM's order**, Constantin jumps out of the dark zone with his shovel. The visitors run to Corridor and he chases them. |
| 9 | Corridor → Starting room | | Constantin chases them into Starting room, where one hidden actor lies in wait. |
| 10 | Starting room → First bathroom | Break the lock on a chest using information from the paper found at step 7. | Constantin chases them into First bathroom, then goes back to the GM room, picks up an **ice axe**, and returns to swing at them. As he swings, **the GM cuts the lights in First bathroom**. He slips out in the dark, the GM turns the lights back on, and he seems to have vanished. If the GM doesn't cut the lights, he walks out in plain sight: no extra scare, and the visitors laugh or cringe. He returns to the GM room. The actors hiding in Starting room also go back to the GM room. |
| 11 | First bathroom → Starting room | The key from the chest unlocks a vault with a paper inside. The **vault paper** tells them to move the arms of an **analog clock** to a specific hour so they can advance to Gates. That hour is also the **code for the gate padlock** (step 14). | None: a breather after the ice axe. Setting the clock unlocks nothing; it only teaches them the padlock code. |
| 12 | Starting room → Corridor | | On the way to Gates, an actor leaves the GM room the back way (End, Radio, Bars) and **waits in Level 0** for the visitors to reach Gates. |
| 13 | Corridor → Infirmary | | The actor is still waiting in Level 0. |
| 14 | Infirmary → Gates (through the dark zone) | At Gates they open the padlocked gate to Level 0 using the clock hour from the vault paper (step 11) as the code. | The actor in Level 0 **bangs on the gate** from the inside (this must be done by an actor), then circles back the long way (Bars, Radio, End, Welcome area, Corridor) to the dark zone. Other actors come from the GM room through Welcome area and Corridor to the dark zone and terrorize the visitors at Gates. |
| 15 | Gates → Level 0 | In Level 0 they find the screwing device that mounts on the panel in Screw. | Once the visitors open the gate, the actors in the dark zone go back to the GM room through Corridor and Welcome area. |
| 16 | Level 0 → Bars, up to the door to Radio | The **barred-door paper** tells them to mount the screwing device on the panel (the board) in Screw so the tunnel light turns on, and that the Prospector must go into the Tunnel first. | **Handoff:** an actor waits behind the barred door to Radio (reached from the GM room through End). When the visitors arrive he pounces at the bars and **passes the paper through a hole in the door**. A Tunnel actor, meanwhile, goes from the GM room through Corridor, Infirmary, Gates, Level 0 and Screw into the Tunnel and hides at its far end. |
| 17 | Bars → Screw | Mount the screwing device on the panel (bottom-right corner of Screw). The tunnel lights come on, but only if the Prospector goes into the Tunnel first. | The barred-door actor goes back to the GM room through End and Welcome area. |
| 18 | Screw → Tunnel | Crawl almost to the end. | **Handoff:** the Tunnel actor trades a key for the plastic tag from Second bathroom. |
| 19 | Tunnel → Screw | Crawl back out. | As the last visitor leaves, the Tunnel actor **grabs their leg** and drags them back. |
| 20 | Screw → Bars | The Tunnel key opens the barred door. | Once the visitors leave for Bars, the Tunnel actor climbs out and zombie-walks toward them while they try the lock. He then returns to the GM room through Level 0, Gates, Infirmary, Corridor and Welcome area. Once he is back, actors place the **evacuation order** on the desk in the Infirmary (read at step 31). |
| 21 | Bars → Radio | A paper says everyone returns to Infirmary except the visitor with the communications role, who stays in Radio. | |

**Step 1 in detail (opening sequence).**

| Beat | Visitors | Actor | Lights |
|---|---|---|---|
| 1. Entry | Walk in blindfolded, in single file, through the door from Corridor | Walks in with them, then locks himself in and locks that door | On |
| 2. Line-up | Stop at the bottom of the room, lined up against the wall | Goes to stand in front of the closet (top-left corner) | On |
| 3. Countdown | Wait, still blindfolded | Waits in front of the closet | Off. A speaker in the room announces the start of the round: 5, 4, 3, 2, 1 |
| 4. Zero | Untie their blindfolds and see him in flashes | Runs at them and scares them | Strobe for 3–4 seconds |
| 5. Exit | Left in the dark | Sneaks into the closet, which closes behind him, and leaves through the hidden passage | Off, then back on automatically once he is in the closet |

- The whole sequence is **automatic**. The game timer and the progress bar start with step 2.
- **The GM picks the actor.** It can be any basic actor, not a fixed character. He uses one of the 2 active slots until he is back in the GM room.
- The scare **raises the visitor fear meter** but costs the actor **no stamina**.
- The visitors already have their **role papers**: they get them off camera, before the game starts.
- The strobe needs a photosensitivity warning and an option to replace it with a softer effect.
- The **speaker** is near the closet. The **strobe** is in the middle of the ceiling.
- **Line-up:** the opening to Unnamed room (north) is in the middle of the bottom wall, so two visitors stand on each side of it.
- **Corridor door:** a single door, about 1.5 m wide.
- **Closet:** about 1.5 × 1.5 m, in the north-west corner.
- **Fear drain:** 0.3 per second (tunable), so the scare still slows the start of step 2.
- The way to Unnamed room (north) is an **open doorway with no door**, so it is never closed. The visitors still can't leave through it until they have found all 4 paper pieces (step 2).

**Step 2 in detail (paper pieces and lever).**

- **Searching:** the visitors spread out and each searches alone, wandering in random directions until they go for a hiding place (see "Searching for papers", §6.2).
- **Progress bar:** it fills from what the visitors really do: 15% per paper piece (four pieces), 20% for reading the paper, 20% for the lever. It fills gradually while they work, and fear slows it.
- **Length:** about 60–90 seconds if the visitors stay calm (tunable in `PaperStageSettings`).
- **Staying in the room:** until all 4 paper pieces are found, the visitors can only move around in Starting room. The doorway to Unnamed room (north) has no door, so the limit is in their navigation; actors are not affected. Once the last piece is found the way is open, but they still read the paper and pull the lever before they go.
- **How it is built:** one shared NavMesh, no separate one for this step. The doorway gets its own NavMesh area, `StartingRoomExit` (a NavMesh Modifier Volume), which the visitors' NavMeshAgents leave out of their Area Mask until the last piece is found.
- **Paper pieces:** hidden inside the analog clock, inside a second closet (not the actor's closet), inside a piece of luggage, and behind a doll tied with a rope to a pillar (between the doll's back and the pillar).
- **Assembling:** they put the pieces together on the floor, in a lit spot, so they can read the paper. If the GM turns the lights off, they stop reading until the lights are back (5 seconds at most, see §6.6).
- **Lever:** visible from the start, on the right wall near the bottom-right corner. Pulling it is **required**: the visitors can't finish the stage without it. After they read the paper, the visitor nearest the lever pulls it. *Later:* pulling it early, before reading the paper.
- **End of the step:** the bar is complete once the paper is read and the lever is pulled. Step 3 starts when the first visitor enters First bathroom.
- **Door bang:** the GM orders it, and any free actor can do it, not only the step 1 actor. It can be repeated, and each use costs stamina. It is the only scare available in Starting room during step 2. It can still be ordered during step 3, until the Corridor door is unlocked.
- **Bucket actor:** the GM sends him to Second bathroom during this step, from the GM room or from where he was sent ahead to wait (§6.3). He is late if he reaches the bucket after the visitors have arrived in First bathroom. He still lowers it, so they get the key, but the scare is weak or fails completely.

**Step 3 in detail (bucket handoff).**

- **The buckets:** one chain hangs through the hole in the wall, with a bucket on each end: one in First bathroom, one in Second bathroom.
- **Lowering it:** once the bucket actor is in Second bathroom, the GM presses a button and he lowers the bucket with the key.
- **The scare:** the bucket comes crashing down on its chain as if a ghost moved it. The visitors never see the actor.
- **Fallback:** if the GM does not send an actor or never presses the button, the bucket comes down by itself after about 30 seconds (tunable), with no scare.
- **The key:** one visitor takes it from the bucket and they go back to the door in Starting room.
- **Unlocking:** the visitor with the key unlocks the door (about 4 seconds when calm). The more scared they are, the slower it goes and the more often they drop the key; calm visitors never drop it. It pauses while the GM has the Starting room lights cut.
- **Progress bar:** it fills when the key is taken, brought back to the door and used to unlock it. The step ends when the door opens.
- **Other scares:** none in First bathroom during this step for now.

**Door beats.** The bangs on the staff door to Welcome area (step 5) play by themselves; they need no actor and use no active slot. The bangs on the Starting room door (step 2) and on the gate to Level 0 (step 14) **must be done by an actor**.

**Steps 22–35: route from the level map.** The route is known, but the map has no actor beats for these steps yet. **These steps are on hold and won't be designed for now.** Step 22 is the first step after the split; the separator line "The group splits" in the level map sits above it and is not a step.

- **Main visitors (steps 22–26):** Radio → Bars → Level 0 → Gates → Infirmary (through the dark zone). Step 26 is the lights-on cue: once in Infirmary, the visitors move freely through Infirmary, Corridor, Starting room, both bathrooms and both unnamed rooms.
- **Communications visitor (steps 27–30):** chased out of Radio through Bars, Level 0 and Gates to Infirmary, where they rejoin the others.
- **Evacuation (steps 31–35):** the **evacuation order** is a paper. It says they will hear an evacuation alarm and must head to End through Gates. Light then guides everyone from Infirmary through Gates, Level 0, Bars and Radio to End.

**Key items:**

| Item | Where | Step | What it does |
|---|---|---|---|
| Paper pieces (4) | Starting room (analog clock, second closet, luggage, behind the doll on the pillar) | 2 | Form the paper about the lever and First bathroom |
| Lever | Starting room (right wall, near the bottom-right corner) | 2 | Unlocks the 3Z door from Corridor to Infirmary |
| Closet | Starting room (top-left corner) | 1–2 | Opens before the actor goes in and closes after he leaves. Inaccessible to visitors. |
| Bucket on a chain | Bathroom wall hole; hangs in First bathroom | 3 | Lowered by the bucket actor in Second bathroom; holds the Corridor door key |
| Corridor door key | Bucket | 3 to 4 | Opens the door from Starting room to Corridor |
| Paper pieces (4) | Infirmary | 6 | Form the paper about the meds and the retreat to 3Z |
| Meds and hospital table | Infirmary (table center-left) | 6 | Placing the meds leads to the GM's alarm |
| Wheelchair | Dark zone | 5 | Pushed out of the dark into the Infirmary, at the visitors, by any actor already waiting in the dark zone |
| Plastic tag | Second bathroom bucket (top-left corner) | 7 | Traded in the Tunnel at step 18 |
| Paper | Second bathroom | 7 | Holds the information for the chest lock |
| Chest | First bathroom | 10 | Holds the vault key |
| Vault | Starting room (middle-left) | 11 | Holds the vault paper |
| Vault paper | Inside the vault | 11 | Says to set an analog clock to a specific hour to advance to Gates; the hour is the padlock code |
| Analog clock | Starting room, north wall, right of the closet (between the closet and the door to Corridor) | 11–14 | Its arms are set to the hour from the vault paper |
| Padlock | Gate to Level 0 (Gates) | 6, 14 | Constantin may close it at step 6; the gate code opens it at step 14 |
| Gate code | The clock hour from the vault paper | 11, 14 | Opens the padlocked gate to Level 0 |
| Screwing device | Level 0 | 15 | Mounts on the Screw panel |
| Barred door and paper hole | Between Bars and Radio | 16 | The barred-door paper is passed through a hole in the door |
| Barred-door paper | Handed over at the barred door | 16 | Mount the screwing device on the Screw panel so the tunnel light turns on; the Prospector goes into the Tunnel first |
| Screw panel | Screw (bottom-right corner) | 17 | Turns on the tunnel lights if the Prospector enters first |
| Tunnel key | Tunnel actor | 18 | Opens the barred door between Bars and Radio |
| Radio paper | Radio | 21 | Splits the visitors |
| Evacuation order (paper) | On the desk in the Infirmary | 20 (placed), 31 (read) | Placed by actors once the Tunnel actor is back in the GM room. Says they will hear an evacuation alarm and must head to End through Gates |
| Role papers | Every visitor | Before the game, off camera | Includes the Prospector and the communications role |

Positions are as seen on the level map, north up.

**Per stage, the game data defines:** its room, clue items and hiding spots, puzzle spot(s), what it unlocks, an optional story handoff, base progress rate. **Per room:** camera positions, actor hiding spots (closets, dark corners) and service corridor entrances.

### 6.6 CCTV and cameras

- The GM sees the bunker **only through CCTV cameras** in each room, switched from a camera panel. CCTV view has grain, scanlines and a green tint.
- An **overview map** (top-down RTS-style camera) shows the floor plan with visitor and actor icons, used to give orders.
- **Lights:** the GM can turn any light in the bunker on or off, from an in-game light panel or a button (exact UI to be decided). Lights are not a room control, so they are always available. A light the GM turns off comes back on by itself after **5 seconds** (tunable) if the GM has not turned it on already.
- Under each feed, a control strip shows that room's room controls (§6.3). It appears only while the room is in use and has controls available.

### 6.7 Game results (tycoon economy later)

Money, reputation and the shop are **excluded for now**. The current results screen only shows the game outcome.

At the end of each game (current scope):

- **Result:** visitors stopped (win), forfeited ("You win" screen), or escaped (loss), and how far they got.

*Later:* reputation, which goes up when visitors leave terrified and impressed and down when they escape easily.

*Later:* spend money in the shop on:

- **Hiring** more actors
- **Training** actors (more stamina, faster recovery, stronger scares)
- **Costumes** (monster outfits that raise fear power)
- **Props** (throwable objects, closets/hiding spots, noise makers)
- **Cameras** (cover more of the bunker)
- **GM room upgrades** (better couch, soda machine → faster stamina recovery)
- **Active cap** (more actors in the bunker at once: 2 → 3 → 4)

Harder visitors (braver, faster solvers, more of them) arrive as reputation grows.

### 6.8 Lights

Lighting is part of the Act I script:

- **Opening sequence (step 1):** the lights go off for the speaker countdown, a strobe runs for 3–4 seconds while the actor scares the visitors, then the lights go off again so he can slip into the closet. They come back on automatically once he is inside. See §6.5.
- **Light guidance:** light guides the visitors back to Infirmary (step 7), and during the evacuation light guides everyone from Infirmary to End (steps 31–35).
- **GM light cut (step 10):** while Constantin swings his ice axe in First bathroom, the GM cuts the lights, lets him slip away, then turns them back on so he seems to vanish. The GM does this with the light controls (§6.6).
- **Lights on** after the split: once the main visitors are back in Infirmary (step 26), the lights are on and they move freely through Infirmary, Corridor, Starting room, both bathrooms and both unnamed rooms.
- **Darkness raises fear.** The Dark zone between Infirmary and Gates is unlit, and actors wait there to pounce on visitors in Infirmary.

In the MVP, the GM can turn any light on or off, with lights staying off for 5 seconds at most (light panel or button, UI to be decided), and the other light cues are scripted per stage.

---

## 7. Controls and UI

Designed for **tap/click only** from day one so the mobile port is easy.

| Action | PC | Mobile (later) |
|---|---|---|
| Select actor | Left click portrait or actor | Tap |
| Choose action | Click action button | Tap button |
| Choose target | Click visitor / spot | Tap |
| Switch CCTV camera | Camera panel click, number keys | Camera panel tap |
| Pan / zoom overview | Drag / mouse wheel | Drag / pinch |
| Send actor on break | Break button | Tap button |
| Turn lights on/off | Light panel or button (to be decided) | Tap |
| Sound the alarm (step 6) | Button (to be decided) | Tap |

HUD layout (landscape):
- **Top:** game timer, current stage name and its room, **stage progress bar** with fill-speed indicator, and the **visitor fear meter**.
- **Center:** CCTV feed (or overview map).
- **Right:** camera list with thumbnails.
- **Bottom:** actor portraits with stamina bars and status (active / tired / on break), action buttons for the selected actor. Room controls sit on each CCTV feed, not in this bar.
- No per-visitor fear display. Fear is shown only as the visitor fear meter in the top bar.

UI rules: large buttons (min ~88 px at 1080p), no hover-only info, Unity **Input System** with pointer + touch bindings, **Canvas Scaler** at 1920×1080 reference, respect safe areas.

---

## 8. Technical showcase (for grading)

1. **CCTV camera system:** multiple cameras rendering to RenderTextures, camera switching, custom URP post effect (grain, scanlines, vignette, tint), plus a Cinemachine overview camera.
2. **NavMesh actor AI:** actors path through rooms and hidden service corridors; off-mesh links for closets and doors; abduction drags a visitor along a path into a dark zone.
3. **Visitor perception and emotion AI:** sight cones (raycast + angle), hearing radius for noise events, a fear model with decay, and a state machine / utility AI (Search, Solve, React, Regroup, Hide, Freeze).
4. **Fear-driven progress system:** the visitor fear meter is the AI's emotional state, and it drives the stage progress bar.
5. **Stamina and autonomous break behavior:** actors decide on their own to return to the GM room and play idle activities.
6. **Dynamic lighting with URP:** dark zones, flicker, light probes; baked + realtime mix for performance.
7. **Data-driven design:** actors, actions, visitors, rooms and upgrades as ScriptableObjects for balancing without code changes.
8. **Event-driven architecture:** scares, noises and clue events through an event bus so AI and UI stay decoupled.

---

## 9. Suggested Unity project structure

```
Assets/
  _Project/
    Art/
      Models/        Materials/     Textures/     Animations/    VFX/
    Audio/
      Music/         SFX/           Ambience/
    Prefabs/
      Actors/        Visitors/      Props/        Rooms/         UI/
    Scenes/
      Boot.unity          // loads managers, then MainMenu
      MainMenu.unity
      Act1_Shelter.unity  // the game level (all Act I rooms + GM room)
      Sandbox_AI.unity    // test scene for AI tuning
      Sandbox_Step1.unity // test room for the step 1 opening (not a copy of the real room)
      Sandbox_Step2.unity // test room for step 2 (paper pieces, lever, door bang)
      Sandbox_Step3.unity // test rooms for step 3 (bucket handoff)
      Sandbox_Step4.unity // the step 3 rooms plus Corridor, for the unlocking and step 4
      Sandbox_Step5.unity // the same rooms, for the staff door bangs and the wheelchair
      Sandbox_Step6.unity // the same rooms, for the meds puzzle and the alarm
      Sandbox_Step7.unity // the same rooms, for the plastic tag and the light path
      Sandbox_Step8.unity // the same rooms, for Constantin's jump-out and chase
      Sandbox_Step9.unity // the same rooms, for the chase into Starting room and the ambush
      Sandbox_Step10.unity // the same rooms, for the chest and the ice axe swing
      Sandbox_Step11.unity // the same rooms, for the vault and the analog clock
      Sandbox_Step12.unity // the same rooms, for the walk to Corridor and the gate actor
      Sandbox_StepN.unity // one per step, built and tested before the step goes into Act1_Shelter (§0.1)
    ScriptableObjects/
      Actors/        // ActorDefinition (stats, costume)
      Actions/       // ScareAction assets (ClosetJump, Jumpscare, Grab, StealShoes, Throw, Noise)
      Visitors/      // VisitorArchetype assets
      Rooms/         // RoomDefinition (cameras, hiding spots, corridor entrances, room controls, scenario buttons)
      Stages/        // StageDefinition (room, clues, unlocks, handoff, base rate)
      Upgrades/      Balancing/
    Scripts/
      Core/          // GameManager, GameSession, GameTimer, EventBus, SaveSystem (later)
      Rooms/         // RoomController, StageController, StageProgressBar, ClueItem, PuzzleSpot, LockedDoor, KeyItem
      Story/         // HandoffRequest, LightCues
      Cameras/       // CCTVCamera, CameraSwitcher, OverviewCamera
      Actors/        // ActorController, Stamina, GMRoomBehavior
      Actions/       // ScareActionBase + one class per action
      Visitors/      // VisitorBrain, FearModel, Perception, VisitorCoordinator
      Economy/       // Wallet, Reputation, Shop (later)
      Input/         // InputActions + SelectionController
      UI/            // HUD, ActorBar, CameraPanel, ResultsScreen, ShopUI
      Editor/        // editor-only tools
      Tests/         // EditMode tests for pure logic (see 9.1, rule 7)
    Settings/
      URP/           // PC_High, Mobile_Low
      Input/
  ThirdParty/
```

Recommended packages: **Universal RP**, **Input System**, **Cinemachine**, **AI Navigation**, **TextMeshPro**. Optional: **DOTween**.

Conventions: one MonoBehaviour per file, PascalCase, ScriptableObjects hold data, MonoBehaviours hold behavior. Use **Git + Git LFS** and Unity's `.gitignore`, Asset Serialization set to *Force Text*.

### 9.1 Code architecture

These rules apply to every script in the project. Each one says what to do, why it matters here, and an example from this game.

Diagrams: `Docs/Architecture.md`.

**1. Data in ScriptableObjects, state in plain C#.**
- *What:* definitions are assets that are only read at runtime: ActorDefinition, ScareAction, VisitorArchetype, StageDefinition, RoomDefinition, upgrades. Values that change during a game live in plain C# objects owned by a MonoBehaviour.
- *Why:* balancing fear, stamina and fill rates (§13, the biggest risk) happens in the Inspector without code changes. Writing to an SO during play changes the asset itself in the editor, and the change stays after Play mode stops.
- *Example:* `ActorDefinition` holds max stamina 100 and recovery 5/s. `ActorState` holds the current stamina 37 and the cooldown timers.

**2. Event bus for everything that "happens".**
- *What:* one typed `EventBus` in `Scripts/Core`. Events are small structs: `ScareEvent`, `NoiseEvent`, `ClueFound`, `StageCompleted`, `HandoffRequested`, `ActorExhausted`, `GameEnded`. Systems publish them, and any system can listen. Subscribe in `OnEnable`, unsubscribe in `OnDisable`.
- *Why:* one scare touches the visitor fear meter, the stage bar, the HUD and audio. Without events, the actor script would have to know about all of them.
- *Example:* a closet jump-out publishes `ScareEvent(position, strength)`. `Perception` decides which visitors noticed it, and the HUD flashes. The actor knows none of them.

**3. One-way dependencies.**
- *What:* `Core` knows nothing about the game. Gameplay systems (Rooms/Stages, Visitors, Actors, Actions, Economy) talk through events, interfaces and SO data. `UI` only reads state and listens to events, and holds no game rules.
- *Why:* each system can be built, tested and replaced on its own, and a bug in the UI can't break the rules.
- *Example:* Visitors never reference Actors. A visitor reacts to a `ScareEvent` its `Perception` noticed, whether an actor, a handoff or a scripted light cue caused it.

**4. State machines for AI.**
- *What:* each AI state is a small plain C# class with `Enter / Tick / Exit`. The brain holds the current state and switches it.
- *Why:* the behaviors in §6.2 and §6.4 are clear states, a state machine is easy to debug (show the state name over the head) and it is a grading point (§8.3). Utility scoring that picks the best state can be added later without a rewrite.
- *Example:* VisitorBrain: Search, Solve, React, Regroup, Hide, Freeze, FollowLight. Actor: Idle, Moving, Hiding, Performing, Exhausted, OnBreak. At 0 stamina an actor goes to Exhausted, which walks it to the GM room (§6.4).

**5. Command pattern for GM orders.**
- *What:* select actor → choose action → choose target builds one `ActorCommand` object, and the actor executes it.
- *Why:* mouse, touch and UI buttons all create the same command, so the mobile port (§7) needs no new logic. Commands can also be queued or cancelled later.
- *Example:* `new ActorCommand(actor: selectedActor, action: ClosetJump, target: StartingRoomCloset)`. A story handoff is also a command: `HandoffCommand(step 3, bucket)`.

**6. Strategy for scare actions.**
- *What:* `ScareActionBase` defines `CanExecute(actor, target)` and `Execute(actor, target)`. Each action is one subclass plus a ScareAction asset with its cost, cooldown, fear amount and best conditions.
- *Why:* the MVP has 4 actions and the stretch adds more (§10). A new action is a new class and a new asset, and the actor code doesn't change.
- *Example:* `StealShoes` extends the grab behavior and adds a slow-down. Its asset sets stamina cost 30 and cooldown 20 s.

**7. Pure logic kept testable.**
- *What:* the fear model, `searchEfficiency`, stage bar fill, stamina drain and money/reputation math are plain C# functions with no MonoBehaviour. EditMode tests (Unity Test Framework) live in `_Project/Scripts/Tests/`.
- *Why:* the numbers decide whether the game is fun. Tests catch a balancing change that breaks a rule in seconds, without playing a game.
- *Example:* a test checks that `searchEfficiency(fear: 80)` returns 0.15 (§6.1) and that the bar never passes 100%.

**8. Few managers, no singleton chain.**
- *What:* the `Boot` scene creates `GameManager` and `GameSession`. Scene objects get references through `[SerializeField]` fields set in the Inspector. No `FindObjectOfType`, and no `static Instance` except on the EventBus.
- *Why:* hidden global access makes it unclear who changes what, and it breaks when scenes load in a different order.
- *Example:* `StageController` gets its `StageDefinition` list and `StageProgressBar` through the Inspector, not by searching the scene.

**9. Assembly definitions and namespaces.**
- *What:* three assemblies, created with the first scripts (Week 5): `BunkerMaster.Runtime` (Scripts), `BunkerMaster.Editor` and `BunkerMaster.Tests`. Namespaces match the folders: `BunkerMaster.Core`, `BunkerMaster.Visitors`, `BunkerMaster.Actors`, and so on.
- *Why:* faster compiles, editor code never ships in a build, and the assembly references make rule 3 visible.
- *Example:* `BunkerMaster.Tests` references `BunkerMaster.Runtime` to test `FearModel`. Runtime code never references Tests or Editor.

**10. Code style.**
- *What:* one class per file, and the file name matches the class. PascalCase for types and methods, `_camelCase` for private fields. `[SerializeField] private` instead of public fields. `[Header]` and `[Tooltip]` on tunables, `[RequireComponent]` where a script needs another component.
- *Why:* consistent code is quicker to read back months later, and the professor can read it too.
- *Example:* `[SerializeField, Tooltip("Fear lost per second when calm")] private float _fearDecay = 2f;`

**11. Debug as you go.**
- *What:* every system gets a way to see it working: Gizmos for sight cones and hearing radius, an on-screen overlay with the visitor fear and the current fill rate (§13), and the AI state name over each character. `Sandbox_AI` is for tuning without a full game.
- *Why:* AI bugs are invisible without this, and the overlay also shows the systems in the grading video.
- *Example:* toggle the overlay with F1 to see "Visitor fear 64 · Scared · fill ×0.4 · Visitor 2: Regroup".

**12. Git habit.**
- *What:* one feature branch per milestone (e.g. `stage-system`, `cctv`), merged into main when it works. Commits are small and named after what changed. The developer stages and commits.
- *Why:* main always opens and plays, and a broken experiment can be thrown away.
- *Example:* `stage-system` holds Week 5 and merges into main after steps 1–2 play through.

#### SOLID

The rules above follow the SOLID principles:

- **S, Single responsibility:** one class, one job. `FearModel` computes fear, `Perception` senses, `VisitorBrain` decides, `StageProgressBar` fills, and the UI only displays. SOs hold data, MonoBehaviours hold behavior (rules 1, 3, 4).
- **O, Open/closed:** new scare actions, AI states and stages are added as new classes or assets without editing existing code (rules 4, 6, and StageDefinition assets).
- **L, Liskov substitution:** any `ScareActionBase` subclass or AI state can stand in for its base. Callers never check the concrete type (rules 4, 6).
- **I, Interface segregation:** small interfaces instead of one large one: `IScareable` (visitors), `IStaminaUser` (actors), `IInteractable` (clues, puzzle spots, doors).
- **D, Dependency inversion:** systems depend on events, SO definitions and interfaces, not on each other's concrete classes. References come in through `[SerializeField]`, not `Find` (rules 2, 3, 8).

Pragmatic limit: apply SOLID where it pays off. A one-off script such as a flickering light doesn't need an interface or an event.

### 9.2 Scene naming

Pattern: **`Type_Room_Detail`**. The type comes first, so a Hierarchy search for `Wall_` or `DoorHole_` finds all of them.

| What | Pattern | Example |
|---|---|---|
| Floor | `Floor_Room` | `Floor_StartingRoom` |
| Wall | `Wall_Room_Side` | `Wall_StartingRoom_West` |
| Several wall pieces on one side | `Wall0_`, `Wall1_` | `Wall0_StartingRoom_South` |
| Wall piece with a door gap | `DoorHole_Room`, plus the side if the room has several | `DoorHole_StartingRoom_South` |
| The door that moves | `Door_RoomA_RoomB` | `Door_StartingRoom_Corridor` |
| Stairs | `Stairs_Room` | `Stairs_Gates` |
| Prop, light, camera, marker | `Prop_`, `Light_`, `Cam_`, `Marker_` + room + name | `Marker_StartingRoom_ClosetFront` |

- Full room names in PascalCase: `StartingRoom`, `UnnamedRoomNorth`, `GMRoom`, `Level0`.
- **Sides follow the level map, not Unity's axes.** The level is turned 90°: map north is +X, south is -X, west is +Z, east is -Z.
- No spaces or brackets. Rename Unity's automatic "(1)" copies right away.
- **Hierarchy:** `Level` (holds the NavMesh Surface) → one parent per room (the 16 areas, `GMRoom`, `ServiceCorridors`) → `Geometry`. Add `Props`, `Lights` and `Markers` next to `Geometry` when a room needs them. A shared wall goes under the room in its name.

---

## 10. Scope

### MVP (semester goal)

*MVP = minimum viable product: the smallest version that must work by the end of the semester.*

- **Act I only**, with **steps 1–7** fully implemented: 4 paper pieces → lever (3Z) → bucket key → Corridor → Infirmary meds + alarm → plastic tag. The bucket handoff (step 3) is dispatched by the GM, and the bucket comes down by itself if the GM does nothing.
- Stage progress bar driven by the visitor fear meter; stage completion, unlock and reset
- Visitor fear meter with forfeit (forfeit ends the game on a "You win" screen)
- Clown scenario actions in the Infirmary (basic scares, including the shoe steal, and one-shot actions). The StealShoes effect is therefore built in the MVP.
- GM light controls (any light, off for 5 seconds at most; panel or button, UI to be decided)
- Constantin in steps 6–7 (closes the padlock at step 6, waits in the dark zone); his chase in steps 8–10 is stretch
- Game timer of 5–10 minutes with win/lose
- **3 hired actors, 2 active at once**, with stamina, autonomous GM room behavior and idle animations
- A fixed set of **4 visitors**
- At least 4 scare actions: closet jump-out, jumpscare, grab & abduct, make noises
- 1–2 visitor archetypes with perception and fear AI
- CCTV cameras + overview map
- Results screen (game outcome only)
- PC build with tap-friendly controls

### Stretch

- Steal shoes as a standalone action for any actor (the clown's shoe steal is MVP), and throw object
- Steps 8–21: Chase action, Gates → Level 0 → Bars → Screw → Tunnel → Radio (with the step 16 and 18 handoffs)
- Steps 22–35 (on hold, not designed yet): visitor split, chase of the Communications visitor, evacuation
- More visitor archetypes and harder visitor sets
- Later: tended room controls, anti-stall rule, money, reputation, shop, purchasable cameras, tycoon layer
- Mobile (Android) build
- Localization (EN / RO)

### Out of scope (for now)

- Acts II and III, multiplayer, realistic gore.

---

## 11. Milestone plan (suggested, ~14 weeks)

| Week | Milestone | Deliverable |
|---|---|---|
| 1 | Pre-production | This GDD, Act I room details from the developer, floor plan (done: Act I walkthrough steps 1–21 and level map) |
| 2 | Project setup | Unity + URP project, Git/LFS, folder structure, Input System |
| 3 | Greybox level | Act I rooms + GM room in ProBuilder, NavMesh baked. Fix the blockout gaps from the level map: bucket hole between First and Second bathroom, where Bars stops in the open strip from Radio down to Screw, the Tunnel running off the plan east of Screw. Place markers for the step props at their positions: lever, vault, closet and analog clock (Starting room), bucket (First bathroom), tag bucket (Second bathroom), hospital table, wheelchair and desk (Infirmary), panel (Screw) |
| 4 | CCTV system | RenderTexture cameras, camera panel, CCTV post effect, overview map, room control strip under each feed |
| 5 | Stage system | Stage progress bar, step 1 opening sequence, step 2 (4 paper pieces, lever), stage completion, unlock and reset, game timer |
| 6 | Visitor AI v1 | Search, pick up clues, move between rooms |
| 7 | Perception + fear | Sight/hearing, visitor fear meter, fear states, fear → progress speed, forfeit |
| 8 | **Playable prototype** | Full game of steps 1–7 with 1 actor and 2 actions, placeholder art |
| 9 | Actor actions | Closet jump-out, jumpscare, grab & abduct, noises, scenario buttons (clown lifecycle, wheelchair), GM light controls, alarm button, scripted staff door bangs (step 5), Constantin in steps 6–7 |
| 10 | Stamina + GM room | Stamina, auto-return, idle activities, crew rotation |
| 11 | Results screen | Game results screen (outcome and how far the visitors got). Save/load comes later with money, reputation and the shop |
| 12 | Art pass | Low-poly models, monster costumes, lighting, audio |
| 13 | Polish + balance | Tuning, UI juice, bug fixing, playtests |
| 14 | Final | PC build, gameplay video, presentation slides |

Buffer tip: if behind after week 8, drop steal shoes / throw object and extra archetypes first.

---

## 12. Art and audio

- **Models:** low-poly, flat or gradient-mapped materials, shared texture atlases.
- **Actors:** staff in exaggerated monster costumes with readable silhouettes; funny idle animations in the GM room's break area (soda, cigarette, phone).
- **Visitors:** big-headed cartoon characters with clear fear expressions (wide eyes, shaking, screaming).
- **Lighting:** warm bulbs vs. cold concrete, dark zones for grabs and ambushes.
- **Audio:** low drone ambience, radio static, knocking/scratching, comedic stingers on scares, cartoonish screams.

## 13. Risks

| Risk | Mitigation |
|---|---|
| Balancing fear vs. progress is hard | All rates in ScriptableObjects, debug overlay showing fear and fill rate, sandbox scene |
| Grab/abduct animation is complex | Start with a simple "drag along path + fade to dark", polish later |
| Performance with many cameras | Render only the active CCTV camera at full rate, others at low rate/resolution |
| Act I room details arrive late | Placeholder "find N clues" rooms so development isn't blocked |
| Backtracking route confuses visitors | HUD shows the current stage and its room; light guidance |
| GM stalls story handoffs forever | Anti-stall rule: reputation drain, then automatic handoff after a timeout |
| GM overwhelmed by buttons and meters | Room controls appear only while their room is in use; a meter close to empty is flagged on the feed |

## 14. Open questions

**Numbers, deferred on purpose**
- Visitor fear meter: fill per scare, drain rate, forfeit chance curve.
- Actor stamina, action costs and cooldowns.
- Scenario actions (clown): stamina cost, cooldown, walk time, idle timeout.
- Actor nerves and tended controls (later).

**Undecided**
- Archetypes. Brave and Coward were placeholders and have been removed. The MVP needs 1–2 archetypes, so names and effects are still open.
- Effects of the Medical department and Investigation department roles.
- Hooded figure: appearances beyond the wheelchair push.
- The back way goes through the gate between Level 0 and Gates. If Constantin closes its padlock at step 6, how do actors sent to the dark zone or the Infirmary get there until it is opened at step 14? Step 14 also still sends actors to the dark zone through Corridor.
- Step 6 alarm: beyond letting the visitors retreat, does it do anything (fear, timer, nothing)?
- Is "Send Clown" alone a scare, or only a deployment (the scares are the buttons that appear after arrival)? The current text says deployment only.
- Balance targets: average game length and how often the GM should win. None are set.
- Active cap: steps 5, 6 and 14 still call for "other actors" on top of the named beats. With a cap of 2, are those optional, limited by free slots?
- UI for the light controls and the alarm button (panel or button).
- Evacuation alarm (step 31): who sounds it, the GM (as at step 6) or a script?
- Placing the evacuation order (after step 20): does it use an active actor slot?
- GM lights: is there a cooldown before the GM can turn the same light off again?
- Step 7: is the bucket that holds the plastic tag the Second bathroom end of the step 3 chain, or a separate bucket?
- Step 10: does the 5-second light limit also apply to the light cut that lets Constantin slip away?
- Real wording of the step 2, 6, 7 and 21 papers. Placeholder text and a placeholder chest clue (a 3-digit code, 417) are in `Docs/Papers.md`.

**Later (not in the current scope)**
- Actor beats for steps 22–35. The level map has the route and light cues only.
- Tended controls, actor nerves, and the anti-stall rule's values.
- Money, reputation and the shop.

---

## 15. Changelog

| Version | Date | Changes |
|---|---|---|
| 0.3 | 2026-12-11 | First full GDD: Act I stages, walkthrough and level map. |
| 0.4 | 2026-12-17 | Renamed to BunkerMaster. Added the group fear meter, with forfeit ending the game on a "You win" screen. Clown added to the MVP. Shop, money, reputation and purchasable cameras moved to later. |
| 0.5 | 2026-12-17 | Removed per-visitor fear. Visitors notice actors only when they step out of the dark. Noises are heard. |
| 0.6 | 2026-12-17 | Level map update: Constantin, GM room door, steps 22–35 route, step 10 light cut, step 19 grab, closet in the top-left corner. |
| 0.7 | 2026-12-17 | Decisions: "visitors" used everywhere instead of "group" and "player". Medical and Investigation department roles. Named characters (Constantin, two clowns, hooded figure). Any actor can push the wheelchair. GM sounds the alarm at step 6. GM light toggle from the CCTV feed. Widow removed. Archetypes undecided. Namespaces renamed to BunkerMaster. |
| 0.8 | 2026-12-17 | Staff door bangs (step 5) are scripted with no actor. The Starting room door bang (step 2) and the gate bang (step 14) must be done by an actor. The wheelchair can be pushed by any actor in the Infirmary when the visitors arrive. The GM can turn any light on or off (UI to be decided). The clown's shoe steal stays in the MVP. §6.7 renamed to Game results. Save/load moved to later. Fixed rename slips (multiplayer, `Act1_Shelter.unity`, grammar). |
| 0.9 | 2026-12-17 | Unnamed room (north), Unnamed room (south) and the Dark zone are transit only: visitors pass through between two lit rooms and never stay or search there. |
| 0.10 | 2026-12-17 | Papers: the vault paper (analog clock; its hour is the gate padlock code), the barred-door paper (screwing device, tunnel light, Prospector first), and the evacuation order paper (alarm, head to End through Gates). |
| 0.11 | 2026-12-17 | Analog clock placed in Starting room (north wall, between the closet and the door to Corridor). The evacuation order is placed on the Infirmary desk by actors once the Tunnel actor is back in the GM room. Steps 22–35 on hold. |
| 0.12 | 2026-12-17 | Consistency pass across the GDD and the vault. §0 now maps the vault (Home, room notes, Papers, system notes) and asks for vault notes to be updated with each decision. |
| 0.13 | 2026-12-17 | Placeholder wording for the step 2, 6, 7 and 21 papers and a placeholder chest clue (3-digit code 417), in `Docs/Papers.md`. |
| 0.14 | 2026-12-18 | Step 1 defined as an automatic opening sequence: single-file entry, line-up, speaker countdown, 3–4 second strobe scare, exit through the closet in the dark. Any basic actor, no stamina cost, raises the fear meter. Role papers are handed out off camera before the game. |
| 0.15 | 2026-12-18 | Step 1 details: the GM picks the actor, who uses an active slot until he is back in the GM room; the lights come back on automatically once he is in the closet; speaker near the closet, strobe in the middle of the ceiling; Unnamed room (north) is reached through an open doorway with no door. |
| 0.16 | 2026-12-18 | Step 2 details: visitors search alone; paper hiding places (analog clock, second closet, crate); assembled on the floor in the light; lever on the right wall and required; door bang ordered by the GM, repeatable, costs stamina; a late bucket actor makes the scare fail. |
| 0.17 | 2026-12-18 | Step 2 completed: fourth paper piece behind a doll tied to a pillar; second closet next to the lever, crate by the vault on the left wall; lever works at any time. A late bucket actor still lowers the bucket, with a weak scare or none. Lights the GM turns off come back on after 5 seconds. |
| 0.18 | 2026-12-18 | Step 3 details: two buckets on one chain through the wall; the GM presses a button to lower it; the crash is the scare; it comes down by itself with no scare if the GM does nothing; one visitor takes the key. Doll pillar placed middle right in Starting room. |
| 0.19 | 2026-12-18 | Consistency pass for steps 1–3 across the GDD and the vault. Open questions for step 4 logged. |
| 0.20 | 2026-12-18 | Added §0.1 (how Claude should work) and §9.2 (scene naming). §9 matches the real test folder and lists `Sandbox_Step1`. Open questions for step 1 in the real room logged. |
| 0.21 | 2026-12-18 | Step 1 in the real room decided: two visitors on each side of the opening, 1.5 m Corridor door, 1.5 × 1.5 m closet, fear drain 0.3 per second. §9.2 describes the room hierarchy. |
| 0.22 | 2026-12-18 | Step 1 plays in the real Starting room with placeholder capsules. |
| 0.23 | 2026-12-19 | Workflow rule: each step is first built in its own isolated sandbox scene, then implemented in `Act1_Shelter` once it works as intended (§0.1, §9). |
| 0.24 | 2026-12-19 | Starting room blockout: analog clock, second closet, pillar with the doll, vault and luggage placed. The luggage, by the right wall near the bottom-right corner, replaces the crate as a paper hiding place. The CCTV camera moved to the north end of the west wall. |
| 0.25 | 2026-12-20 | Step 2: the visitors can only move around in Starting room until all 4 paper pieces are found. Built with a NavMesh area on the doorway, on the one shared NavMesh. |
| 0.26 | 2026-12-20 | Step 2 decisions: the bar fills from real tasks (15% per piece, 20% reading, 20% lever); it completes after the paper is read and the lever is pulled, and step 3 starts when the first visitor enters First bathroom; random hiding place per visitor; the visitor nearest the lever pulls it; any free actor can bang on the door; about 60–90 seconds when calm. `Sandbox_Step2` added. |
| 0.27 | 2026-12-20 | New rule wherever visitors search for papers (§6.2): they wander in random directions, and the more scared they are, the lower the chance that they go straight to a hiding place and find the piece. Replaces the fixed random hiding place per visitor from 0.26. |
| 0.28 | 2026-12-20 | Step 2 plays in the real Starting room, right after step 1, with placeholder capsules. Existing rooms and props were not changed. |
| 0.29 | 2026-12-20 | Vault: every step from 1 to 35 has its own note in `Docs/Steps/`, all in the same format. The step 1–3 details moved there from the room notes. No design changes. |
| 0.30 | 2026-12-20 | Step 3 plays in `Sandbox_Step3` with placeholder capsules. The fear numbers, the choice of actor and the bar shares are assumptions, listed in `Docs/Steps/Step 03.md`. |
| 0.31 | 2026-12-20 | Actors can be sent ahead to wait: to the Dark zone from the start of the game, to the Infirmary at any time after step 1 (§6.3). For now the bucket actor takes the short way through Corridor. Step 3 plays in `Act1_Shelter`, right after step 2, with a second actor in the GM room. |
| 0.32 | 2026-12-20 | First bathroom gets a ceiling light in the corner next to its CCTV camera. The GM can cut it like any other light (§6.6). |
| 0.33 | 2026-12-22 | Step 4 decided and built: it is only the walk to the 3Z door, with no bar of its own. Unlocking the door is the end of step 3, and scared visitors can drop the key. The door stays open, and an actor caught at it gives a small scare. Corridor gets a CCTV camera, and the GM can cut its light. |
| 0.34 | 2026-12-24 | The step 5 wheelchair stands in the dark zone, and an actor already waiting there pushes it into the Infirmary at the visitors. Replaces the push by an actor in the Infirmary (0.8). Step 5 plays in `Sandbox_Step5` and in `Act1_Shelter`, right after step 4, without the clown. The Infirmary gets a ceiling light and a CCTV camera. The step 5 numbers are assumptions, listed in `Docs/Steps/Step 05.md`. |
| 0.35 | 2026-12-24 | Actors sent to wait in the dark zone or the Infirmary take the back way from the GM room (End, Radio, Bars, Level 0, Gates) instead of Corridor (§6.3). The bucket order still uses the short way when he starts from the GM room. |
| 0.36 | 2026-12-29 | Added `AGENTS.md` and the agent team (§0.1). No design changes. |
| 0.37 | 2026-12-29 | Step 6 plays in `Sandbox_Step6`, not in `Act1_Shelter` yet. Its numbers, hiding places and alarm rules are assumptions, listed in `Docs/Steps/Step 06.md`. |
| 0.38 | 2026-12-29 | Step 7 plays in `Sandbox_Step7`, not in `Act1_Shelter` yet. Its numbers, the separate tag bucket and the light path are assumptions, listed in `Docs/Steps/Step 07.md`. |
| 0.39 | 2026-12-29 | Step 8 plays in `Sandbox_Step8`, not in `Act1_Shelter` yet. Its numbers and the automatic jump-out are assumptions, listed in `Docs/Steps/Step 08.md`. |
| 0.40 | 2026-12-29 | Step 9 plays in `Sandbox_Step9`, not in `Act1_Shelter` yet. Its numbers and the GM-ordered ambush with one actor are assumptions, listed in `Docs/Steps/Step 09.md`. |
| 0.41 | 2026-12-29 | Step 10 plays in `Sandbox_Step10`, not in `Act1_Shelter` yet. Its numbers, the chest's place and what happens without a light cut are assumptions, listed in `Docs/Steps/Step 10.md`. |
| 0.42 | 2026-12-29 | Step 11 plays in `Sandbox_Step11`, not in `Act1_Shelter` yet. Its numbers and the placeholder hour (4:15) are assumptions, listed in `Docs/Steps/Step 11.md`. |
| 0.43 | 2026-12-29 | Step 12 plays in `Sandbox_Step12`, not in `Act1_Shelter` yet. The gate actor leaving by himself is an assumption, listed in `Docs/Steps/Step 12.md`. |
| 0.44 | 2026-12-29 | Review of steps 8–12: the GM orders Constantin's jump-out (step 8); one hidden actor is enough (step 9); without the light cut there is no extra scare and the visitors laugh or cringe (step 10); the gate actor leaves by himself (step 12). |
| 0.45 | 2026-12-29 | Step 8: Constantin jumps out by himself after 30 seconds without an order. Step 11: no actor, and setting the clock unlocks nothing; it only teaches the visitors the padlock code. |
