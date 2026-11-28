# Dungeon 10: Eclipse Citadel - layout concepts

Theme: Shattered castle in the sky; day and night swap every 30 s. Boss: The Eclipse Tyrant. Mini-boss: Starfallen General. Twist: Eclipse: +15% damage in their phase (day or night), -15% in the other.
Hazards: Day and night switch every 30 s; soft broken edges; day-only sun-glare fire lanes.
Source: Sheet Maps tab + Notion 'Throne of the Fallen Star: Level Design v1' (old name).
**Placeholders:** room names are from the Notion v1 page; the monster lists per room are placeholders (the sheet has no room tables for this dungeon yet).
Notes: HEIGHT CONFLICT: 'the final climb to the throne' and the Throne Stair zone would climb UP, but the standing rule is one-way step-DOWNS, so these layouts descend (flip to step-ups if the owner prefers; still no stacking). Room names come from the 17 Nov Notion page (old name Throne of the Fallen Star). Zone 1 has no secret room on that page. Monster lists are placeholders.

Monster codes are the sheet's (e.g. GH = Ghoul, GRB = Grave Rattlebone); waves are separated by /.
Picture: `10-eclipse-citadel-sheet.png` (top row = recommended zones 1-3, bottom row = alternates; each with its side view). JSON per zone: `Z<n>-Rec.json` / `Z<n>-Alt.json`.

## Zone 1: Star Ramparts
Feel: shattered sky castle, broken towers, dark beacon fires. **Interaction:** relight the 4 beacons (3 s; beacon 4 is a 10 s hold).

Recommended: seed 2000, route 1176 studs , 240 x 936 studs.
Alternate: seed 6000, route 1176 studs, side rooms: 1-T1 Armoury Vault.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 1-01 Broken Drawbridge | start | 60 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 2 pack(s), 168 studs |  |
| 1 | 1-02 Gatehouse Yard | arena | 48 | Star Knights + Eclipse Rattlebones |  |
|  | -> Trail B | trail | flat | 2 pack(s), 168 studs | soft broken edge |
| 2 | 1-03 Beacon Walk A | arena | 48 | Eclipse SlateSlingers + Eclipse Lantern Shades | Beacon 1 |
|  | -> Trail C | trail | down 12 studs (stairs) | 2 pack(s), 168 studs |  |
| 3 | 1-04 Beacon Walk B | arena | 36 | Eclipse Hounds + Eclipse SlateGuard | Beacon 2 |
|  | -> Trail D | trail | flat | 2 pack(s), 168 studs | soft broken edge |
| 4 | 1-05 Twin Beacon Tower | arena | 36 | waves: Star Knights, Eclipse Hounds, Eclipse MossMender | Beacons 3 + 4 (10 s hold); exit pad |
| side | 1-T1 Armoury Vault (off 1-03 Beacon Walk A) | optional | 48 | guarded chest |  |

Monster zones: 5 room groups, 9 trail packs (one about every 60 studs), 0 elite, 0 mini-boss, 0 boss.
Gates: 4 gate-in, 4 gate-out, 2 open. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 28 points (20 on the main legs, 2 on the exit leg, 6 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 2: Eclipse Court
Feel: court under an endless eclipse, pillars, hanging chains. **Interaction:** survive the 90 s day/night event (4 lantern posts flash before each switch).

Recommended: seed 12007, route 984 studs , 312 x 840 studs.
Alternate: seed 16010, route 1080 studs, side rooms: 2-T1 Mirror Gallery.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 2-01 Court Gate | start | 36 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 2 pack(s), 192 studs |  |
| 1 | 2-02 Dusk Arcade | arena | 24 | Eclipse Hounds + Eclipse Bonebinder |  |
|  | -> Trail B | trail | flat | 2 pack(s), 168 studs | day fire lane |
| 2 | 2-03 Chainbinder Hall | arena | 24 | Star Knights + Eclipse Lantern Shades |  |
|  | -> Trail C | trail | down 12 studs (stairs) | 2 pack(s), 192 studs |  |
| 3 | 2-04 Eclipse Court | event | 12 | day/night waves: Star Knights by day, Eclipse Hounds by night | 4 lantern posts; hazard: day/night switch; mini-boss:  Starfallen General; exit pad |
| side | 2-S1 Hidden Observatory (off 2-02 Dusk Arcade) | secret | 24 |  |  |
| side | 2-T1 Mirror Gallery (off 2-03 Chainbinder Hall) | optional | 24 | hit 4 floating prisms in one night |  |

Monster zones: 4 room groups, 7 trail packs (one about every 60 studs), 0 elite, 1 mini-boss, 0 boss.
Gates: 2 open, 3 gate-in, 3 gate-out, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 29 points (17 on the main legs, 2 on the exit leg, 10 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 3: Throne Stair
Feel: broken stair landings, floating rock, day fire lanes. **Interaction:** break the 3 eclipse chains (4 s channel each).

Recommended: seed 22120, route 1272 studs , 264 x 1152 studs.
Alternate: seed 26036, route 1272 studs, side rooms: 3-S1 Broken Spire Ledge.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 3-01 Stair Foot | start | 12 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 1 | 3-02 Shattered Landing | arena | 0 | Eclipse SlateGuard + Eclipse Rattlebones | hazard: broken edges |
|  | -> Trail B | trail | flat | 1 pack(s), 96 studs | day fire lane |
| 2 | 3-03 Chain Landing 1 | arena | 0 | Star Knights + Eclipse Hounds | Eclipse chain 1 |
|  | -> Trail C | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 3 | 3-04 Chain Landing 2 | arena | -12 | Eclipse Bonebinder + Eclipse SlateSlingers | Eclipse chain 2; hazard: day fire lanes |
|  | -> Trail D | trail | flat | 1 pack(s), 96 studs | day fire lane |
| 4 | 3-05 Throne Stair Summit | arena | -12 | Star Knights + Eclipse Hounds + Eclipse MossMender | Eclipse chain 3 |
|  | -> Trail E | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 5 | B-01 Throne Hall | boss | -24 |  | boss: The Eclipse Tyrant; 4 star prisms + 6 pillars; exit pad |
| side | 3-T1 Crown Vault (off 3-03 Chain Landing 1) | optional | 0 | elite guard | Gloam Bulwark |
| side | 3-S1 Broken Spire Ledge (off 3-04 Chain Landing 2) | secret | -12 |  |  |

Monster zones: 5 room groups, 6 trail packs (one about every 60 studs), 1 elite, 0 mini-boss, 1 boss.
Gates: 4 gate-in, 5 gate-out, 2 open, 1 boss-gate, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 27 points (16 on the main legs, 2 on the exit leg, 9 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

Rules held by every layout (checked by the generator and by `check-layouts.py`): rooms entered from the south; arenas <= 140 studs (boss exempt); 24-stud trails; height only steps down on trails (stairs slope 0.17, ramps <= 0.2, lifts); no stacked or spiral levels; at least 40 studs of rock between areas at different heights; nothing tall on the camera side (south/east) - dress tall rock on north/west only.
