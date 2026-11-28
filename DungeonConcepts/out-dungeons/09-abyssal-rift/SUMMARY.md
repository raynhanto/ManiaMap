# Dungeon 9: Abyssal Rift - layout concepts

Theme: Torn space between worlds. Boss: The Hollow Maw. Mini-boss: Rift Warden. Twist: Void: hits pull you 2 studs toward the monster.
Hazards: Gravity pulls (capped at 8 studs); soft rift edges; void mist -25% healing.
Source: Sheet Maps tab + Notion 'Abyssal Rift: Level Design v1'.
**Placeholders:** room names are from the Notion v1 page; the monster lists per room are placeholders (the sheet has no room tables for this dungeon yet).
Notes: Room names come from the 17 Nov Notion page (its boss is 'The Deep One'; the sheet's newer name The Hollow Maw is used). Zone 1 has no secret room on that page. The Inverted Garden ('walk up the wall pad') is drawn as a normal side room on its own floor: no upside-down or stacked floors. Monster lists are placeholders.

Monster codes are the sheet's (e.g. GH = Ghoul, GRB = Grave Rattlebone); waves are separated by /.
Picture: `09-abyssal-rift-sheet.png` (top row = recommended zones 1-3, bottom row = alternates; each with its side view). JSON per zone: `Z<n>-Rec.json` / `Z<n>-Alt.json`.

## Zone 1: Broken Shore
Feel: floating shore chunks, driftwood, purple rift tears. **Interaction:** close 3 small rifts (3 s; the last is a 10 s hold).

Recommended: seed 1905, route 1104 studs , 384 x 912 studs.
Alternate: seed 5902, route 1128 studs, side rooms: 1-T1 Wreck Cache.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 1-01 Cracked Landing | start | 60 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 2 pack(s), 144 studs |  |
| 1 | 1-02 Splinter Beach | arena | 48 | Void Mosslings + Void Spawn |  |
|  | -> Trail B | trail | flat | 2 pack(s), 144 studs | gravity pull |
| 2 | 1-03 First Rift Cove | arena | 48 | Void Lantern Shades + Void Sporelings | Rift 1 |
|  | -> Trail C | trail | down 12 studs (stairs) | 2 pack(s), 144 studs |  |
| 3 | 1-04 Shard Flats | arena | 36 | Anchor Leeches + Void Spawn | Rift 2 |
|  | -> Trail D | trail | flat | 2 pack(s), 144 studs | gravity pull |
| 4 | 1-05 Third Rift Basin | arena | 36 | Void MossMender + Void Bonebinder + Void Spawn | Rift 3 (10 s hold); exit pad |
| side | 1-T1 Wreck Cache (off 1-03 First Rift Cove) | optional | 48 | guarded chest |  |

Monster zones: 5 room groups, 9 trail packs (one about every 60 studs), 0 elite, 0 mini-boss, 0 boss.
Gates: 4 gate-in, 4 gate-out, 2 open. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 26 points (20 on the main legs, 2 on the exit leg, 4 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 2: Gravity Wells
Feel: upside-down gardens, anchor stones with chains, gravity rings. **Interaction:** hold 3 anchor stones (stand in the ring 25 s each; stones have HP).

Recommended: seed 11902, route 1008 studs , 432 x 768 studs.
Alternate: seed 15901, route 960 studs, side rooms: 2-T1 Floating Cache.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 2-01 Anchor Landing | start | 36 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 3 pack(s), 216 studs |  |
| 1 | 2-02 Pull Terrace | arena | 24 | Void Spawn + Anchor Leeches | hazard: gravity rings |
|  | -> Trail B | trail | flat | 3 pack(s), 216 studs | soft rift edge |
| 2 | 2-03 Horror Pit | arena | 24 | Void Lantern Shades + Void Bonebinder |  |
|  | -> Trail C | trail | down 12 studs (stairs) | 2 pack(s), 168 studs |  |
| 3 | 2-04 Anchor Wells | event | 12 | anchor waves: Anchor Leeches, Void Spawn | 3 anchor stones (25 s each); mini-boss:  Rift Warden; exit pad |
| side | 2-S1 Inverted Garden (off 2-02 Pull Terrace) | secret | 24 |  |  |
| side | 2-T1 Floating Cache (off 2-03 Horror Pit) | optional | 24 | hit 3 gravity plates in 8 s |  |

Monster zones: 4 room groups, 9 trail packs (one about every 60 studs), 0 elite, 1 mini-boss, 0 boss.
Gates: 2 open, 3 gate-in, 3 gate-out, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 27 points (17 on the main legs, 2 on the exit leg, 8 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 3: The Deep Gate
Feel: rift colonnade, void mist, tentacle portals. **Interaction:** seal 3 tentacle portals (4 s channel each).

Recommended: seed 22209, route 1320 studs , 384 x 1176 studs.
Alternate: seed 25920, route 1248 studs, side rooms: 3-S1 Maw Window.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 3-01 Gate Approach | start | 12 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 1 | 3-02 Seer Colonnade | arena | 0 | Void Bonebinder + Void Mosslings | hazard: void mist |
|  | -> Trail B | trail | flat | 1 pack(s), 96 studs | void mist |
| 2 | 3-03 Portal Hall A | arena | 0 | Void Spawn + Anchor Leeches | Tentacle portal 1 |
|  | -> Trail C | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 3 | 3-04 Portal Hall B | arena | -12 | Void MossMender + Void Lantern Shades | Tentacle portal 2 |
|  | -> Trail D | trail | flat | 1 pack(s), 96 studs | void mist |
| 4 | 3-05 Deep Gate Portal | arena | -12 | Void Spawn + Void Bonebinder + Anchor Leeches | Tentacle portal 3 |
|  | -> Trail E | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 5 | B-01 The Deep Maw | boss | -24 |  | boss: The Hollow Maw; 4 anchor stones + 6 rift pillars; exit pad |
| side | 3-T1 Warden's Cache (off 3-03 Portal Hall A) | optional | 0 | elite guard | Tentacle Horror |
| side | 3-S1 Maw Window (off 3-04 Portal Hall B) | secret | -12 |  |  |

Monster zones: 5 room groups, 6 trail packs (one about every 60 studs), 1 elite, 0 mini-boss, 1 boss.
Gates: 4 gate-in, 5 gate-out, 2 open, 1 boss-gate, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 27 points (17 on the main legs, 2 on the exit leg, 8 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

Rules held by every layout (checked by the generator and by `check-layouts.py`): rooms entered from the south; arenas <= 140 studs (boss exempt); 24-stud trails; height only steps down on trails (stairs slope 0.17, ramps <= 0.2, lifts); no stacked or spiral levels; at least 40 studs of rock between areas at different heights; nothing tall on the camera side (south/east) - dress tall rock on north/west only.
