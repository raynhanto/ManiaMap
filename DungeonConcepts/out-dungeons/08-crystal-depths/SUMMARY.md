# Dungeon 8: Crystal Depths - layout concepts

Theme: Glowing crystal mine. Boss: The Prism Eye. Mini-boss: Gazer. Twist: Crystal: reflect 20% of ranged damage taken from the front.
Hazards: Reflected beams (dotted path shown first); mine carts push 4 studs.
Source: Sheet Maps tab + Notion 'Crystal Depths: Level Design v1'.
**Placeholders:** room names are from the Notion v1 page; the monster lists per room are placeholders (the sheet has no room tables for this dungeon yet).
Notes: Room names come from the 17 Nov Notion page. Monster lists are placeholders from the sheet roster (Crystal variants, Shard Bat, Mirror Warden).

Monster codes are the sheet's (e.g. GH = Ghoul, GRB = Grave Rattlebone); waves are separated by /.
Picture: `08-crystal-depths-sheet.png` (top row = recommended zones 1-3, bottom row = alternates; each with its side view). JSON per zone: `Z<n>-Rec.json` / `Z<n>-Alt.json`.

## Zone 1: Mine Shafts
Feel: glowing crystal mine, ore carts, rails, lamp-lit shafts. **Interaction:** restart 3 crystal carts with levers (3 s; cart 3 is a 10 s hold); moving carts push.

Recommended: seed 1808, route 1176 studs , 312 x 984 studs.
Alternate: seed 5800, route 1104 studs, side rooms: 1-S1 Collapsed Seam.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 1-01 Pit Entrance | start | 60 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 2 pack(s), 168 studs |  |
| 1 | 1-02 Loading Dock | arena | 48 | Crystal Mosslings + Shard Bats |  |
|  | -> Trail B | trail | flat | 2 pack(s), 168 studs | cart rail (push) |
| 2 | 1-03 Cart Shed | arena | 48 | Crystal SlateGuard + Crystal Sporelings | Cart lever 1 |
|  | -> Trail C | trail | down 12 studs (stairs) | 2 pack(s), 168 studs |  |
| 3 | 1-04 Winch Tunnel | arena | 36 | Shard Bats + Crystal Burrowroots | Cart lever 2 |
|  | -> Trail D | trail | flat | 2 pack(s), 168 studs | cart rail (push) |
| 4 | 1-05 Switchyard | arena | 36 | waves from both rail tunnels: Crystal SlateSlingers, Mirror Warden | Cart lever 3 (10 s hold); exit pad |
| side | 1-T1 Foreman's Locker (off 1-03 Cart Shed) | optional | 48 | guarded chest |  |
| side | 1-S1 Collapsed Seam (off 1-04 Winch Tunnel) | secret | 36 |  |  |

Monster zones: 5 room groups, 9 trail packs (one about every 60 studs), 0 elite, 0 mini-boss, 0 boss.
Gates: 4 gate-in, 4 gate-out, 2 open, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 31 points (21 on the main legs, 2 on the exit leg, 8 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 2: Mirror Hall
Feel: mirror-polished halls, beams bouncing off crystal faces. **Interaction:** rotate 3 floor mirrors (3 s) to send the wall beam onto 3 door crystals.

Recommended: seed 11814, route 1080 studs , 288 x 936 studs.
Alternate: seed 15801, route 1056 studs, side rooms: 2-T1 Lens Cabinet.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 2-01 Hall Landing | start | 36 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 3 pack(s), 216 studs |  |
| 1 | 2-02 Facet Gallery | arena | 24 | Mirror Wardens + Crystal Mosslings |  |
|  | -> Trail B | trail | flat | 3 pack(s), 216 studs | reflected beam |
| 2 | 2-03 Beam Antechamber | arena | 24 | Shard Bats + Crystal SlateGuard | Fixed mirror (lesson) |
|  | -> Trail C | trail | down 12 studs (stairs) | 3 pack(s), 216 studs |  |
| 3 | 2-04 Mirror Hall | event | 12 | beam waves: Mirror Wardens, Shard Bats | 3 floor mirrors + 3 door crystals; hazard: reflected beams; mini-boss:  Gazer; exit pad |
| side | 2-T1 Lens Cabinet (off 2-03 Beam Antechamber) | optional | 24 | elite guard | Crystal Golem |

Monster zones: 4 room groups, 10 trail packs (one about every 60 studs), 1 elite, 1 mini-boss, 0 boss.
Gates: 3 gate-in, 3 gate-out, 2 open. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 24 points (16 on the main legs, 2 on the exit leg, 6 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 3: Heart Vein
Feel: corrupted crystal vein, geodes, darker corrupt zones. **Interaction:** shatter the 3 corrupted crystals.

Recommended: seed 21963, route 1296 studs , 288 x 1176 studs.
Alternate: seed 25884, route 1248 studs, side rooms: 3-S1 Glowing Pocket.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 3-01 Vein Entry | start | 12 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 1 | 3-02 Geode Cavern | arena | 0 | Crystal Burrowroots + Shard Bats |  |
|  | -> Trail B | trail | flat | 1 pack(s), 96 studs | corrupt zone |
| 2 | 3-03 Corrupted Crystal I | arena | 0 | Mirror Warden + Crystal Sporelings | Corrupted crystal 1 |
|  | -> Trail C | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 3 | 3-04 Corrupted Crystal II | arena | -12 | Crystal SlateGuard + Shard Bats | Corrupted crystal 2 |
|  | -> Trail D | trail | flat | 1 pack(s), 96 studs | corrupt zone |
| 4 | 3-05 Corrupted Crystal III | arena | -12 | Mirror Wardens + Crystal SlateSlingers + Crystal Mosslings | Corrupted crystal 3 |
|  | -> Trail E | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 5 | B-01 Prism Chamber | boss | -24 |  | boss: The Prism Eye; 6 crystal pillars + 4 focus pylons; exit pad |
| side | 3-T1 Vein Strongbox (off 3-03 Corrupted Crystal I) | optional | 0 | elite guard | Geode Lurker |
| side | 3-S1 Glowing Pocket (off 3-04 Corrupted Crystal II) | secret | -12 |  |  |

Monster zones: 5 room groups, 6 trail packs (one about every 60 studs), 1 elite, 0 mini-boss, 1 boss.
Gates: 4 gate-in, 5 gate-out, 2 open, 1 boss-gate, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 29 points (17 on the main legs, 2 on the exit leg, 10 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

Rules held by every layout (checked by the generator and by `check-layouts.py`): rooms entered from the south; arenas <= 140 studs (boss exempt); 24-stud trails; height only steps down on trails (stairs slope 0.17, ramps <= 0.2, lifts); no stacked or spiral levels; at least 40 studs of rock between areas at different heights; nothing tall on the camera side (south/east) - dress tall rock on north/west only.
