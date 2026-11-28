# Dungeon 6: Rimeback Peaks - layout concepts

Theme: Frozen mountain pass in a blizzard. Boss: Rimecoil Wyrm. Mini-boss: Wendigo Stalker. Twist: Frost: hits add chill; 3 chill freezes you for 1 s.
Hazards: Freezing fog slows; chill stacks freeze at 3; avalanche snow rings.
Source: Sheet Maps tab (themes, bosses) + Notion 'Frostveil Peaks: Level Design v1' (old name).
**Placeholders:** room names are from the Notion v1 page; the monster lists per room are placeholders (the sheet has no room tables for this dungeon yet).
Notes: Room names come from the 17 Nov Notion page (written under the old name Frostveil Peaks). Monster lists are placeholders built from the sheet's roster (Frost variants, Ice Wolf, Ridge Ram): the sheet has no room tables for dungeons 6-10 yet.

Monster codes are the sheet's (e.g. GH = Ghoul, GRB = Grave Rattlebone); waves are separated by /.
Picture: `06-rimeback-peaks-sheet.png` (top row = recommended zones 1-3, bottom row = alternates; each with its side view). JSON per zone: `Z<n>-Rec.json` / `Z<n>-Alt.json`.

## Zone 1: Avalanche Trail
Feel: snow trails under avalanche cliffs, freezing fog. **Interaction:** thaw 3 frozen gates at braziers (3 s channel; last one a 10 s hold).

Recommended: seed 1621, route 1152 studs , 312 x 936 studs.
Alternate: seed 5600, route 1152 studs, side rooms: 1-S1 Snowdrift Hollow.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 1-01 Trailhead | start | 60 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 2 pack(s), 144 studs |  |
| 1 | 1-02 Switchback | arena | 48 | Frost Mosslings + Ice Wolves |  |
|  | -> Trail B | trail | flat | 2 pack(s), 144 studs | freezing fog |
| 2 | 1-03 Gate Shelf | arena | 48 | Frost SlateGuard + Frost Sporelings | Brazier 1 (thaws gate 1) |
|  | -> Trail C | trail | down 12 studs (stairs) | 2 pack(s), 168 studs | frozen gate 1 (thaws at brazier 1) |
| 3 | 1-04 Rockfall Ledge | arena | 36 | Ice Wolves + Ridge Ram | Brazier 2; hazard: falling snow rings |
|  | -> Trail D | trail | flat | 2 pack(s), 144 studs | frozen gate 2 (thaws at brazier 2); freezing fog |
| 4 | 1-05 Frozen Gate | arena | 36 | Frost MossMender + Ridge Rams + Frost Burrowroots | Brazier 3 (10 s hold); exit pad |
| side | 1-T1 Hunter's Cache (off 1-03 Gate Shelf) | optional | 48 | guarded chest |  |
| side | 1-S1 Snowdrift Hollow (off 1-04 Rockfall Ledge) | secret | 36 |  |  |

Monster zones: 5 room groups, 9 trail packs (one about every 60 studs), 0 elite, 0 mini-boss, 0 boss.
Gates: 2 gate-in, 2 gate-out, 2 open, 4 objective-gate, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 32 points (22 on the main legs, 2 on the exit leg, 8 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 2: Moonlit Camp
Feel: moonlit camp in a blizzard, tents, firewood. **Interaction:** carry 3 fuel bundles to the camp fire, then defend the fire (it has HP).

Recommended: seed 11635, route 1008 studs , 384 x 696 studs.
Alternate: seed 15601, route 984 studs, side rooms: 2-T1 Frozen Larder.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 2-01 Camp Gate | start | 36 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 2 pack(s), 168 studs |  |
| 1 | 2-02 Tent Row | arena | 24 | Ice Wolves + Frost Mosslings |  |
|  | -> Trail B | trail | flat | 3 pack(s), 216 studs | snow drift |
| 2 | 2-03 Firewood Store | arena | 24 | Ridge Rams + Frost Sporelings | 3 fuel bundles |
|  | -> Trail C | trail | down 12 studs (stairs) | 2 pack(s), 192 studs |  |
| 3 | 2-04 Moonlit Camp | event | 12 | Blizzard waves: Ice Wolves, Frost SlateGuard | Camp fire (has HP); hazard: shrinking blizzard; mini-boss:  Wendigo Stalker; exit pad |
| side | 2-S1 Trapper's Tent (off 2-02 Tent Row) | secret | 24 |  |  |
| side | 2-T1 Frozen Larder (off 2-03 Firewood Store) | optional | 24 | crack 3 ice crates in 8 s |  |

Monster zones: 4 room groups, 8 trail packs (one about every 60 studs), 0 elite, 1 mini-boss, 0 boss.
Gates: 2 open, 3 gate-in, 3 gate-out, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 27 points (17 on the main legs, 2 on the exit leg, 8 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

## Zone 3: Ice Caverns
Feel: glittering ice caves, trapped spirits, cold blue light. **Interaction:** free 3 trapped ice spirits (3 s channel each).

Recommended: seed 22096, route 1248 studs , 336 x 1152 studs.
Alternate: seed 25609, route 1296 studs, side rooms: 3-S1 Crystal Grotto.

| # | Room | Type | Floor y | Monster group | Set pieces |
|---|---|---|---|---|---|
| 0 | 3-01 Cave Mouth | start | 12 |  |  |
|  | -> Trail A | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 1 | 3-02 Icefall Passage | arena | 0 | Frost SlateGuard + Ice Wolves |  |
|  | -> Trail B | trail | flat | 1 pack(s), 96 studs | icicle drop |
| 2 | 3-03 Spirit Cell A | arena | 0 | Frost Burrowroots + Frost MossMender | Ice spirit 1 |
|  | -> Trail C | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 3 | 3-04 Spirit Cell B | arena | -12 | Ridge Rams + Frost Mosslings | Ice spirit 2; hazard: thick fog |
|  | -> Trail D | trail | flat | 1 pack(s), 96 studs | icicle drop |
| 4 | 3-05 Wyrm Gate | arena | -12 | Ice Wolves + Ridge Ram + Frost SlateGuard | Ice spirit 3 |
|  | -> Trail E | trail | down 12 studs (stairs) | 1 pack(s), 120 studs |  |
| 5 | B-01 Wyrm Hollow | boss | -24 |  | boss: Rimecoil Wyrm; 4 ember pylons (warm circles); exit pad |
| side | 3-T1 Frozen Hoard (off 3-03 Spirit Cell A) | optional | 0 | elite guard | Yeti Brute |
| side | 3-S1 Crystal Grotto (off 3-04 Spirit Cell B) | secret | -12 |  |  |

Monster zones: 5 room groups, 6 trail packs (one about every 60 studs), 1 elite, 0 mini-boss, 1 boss.
Gates: 4 gate-in, 5 gate-out, 2 open, 1 boss-gate, 2 secret. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.
AutoRun guide: 26 points (14 on the main legs, 2 on the exit leg, 10 on side branches): room point, starter, every corner, bridge bank pairs; never skipped.

Rules held by every layout (checked by the generator and by `check-layouts.py`): rooms entered from the south; arenas <= 140 studs (boss exempt); 24-stud trails; height only steps down on trails (stairs slope 0.17, ramps <= 0.2, lifts); no stacked or spiral levels; at least 40 studs of rock between areas at different heights; nothing tall on the camera side (south/east) - dress tall rock on north/west only.
