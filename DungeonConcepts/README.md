# Dungeon concepts (ManiaMap generator)

## Current: all dungeons (28 Nov 2026)

```bash
export PATH=$HOME/.dotnet:$PATH
dotnet run -c Release -- dungeons out-dungeons all          # or one key, e.g. 05-stormspire
python3 -I check-layouts.py out-dungeons/*                   # independent rule check
./make-dungeon-sheet.sh 05-stormspire                        # PNGs + <key>-sheet.png (row 1 recommended, row 2 alternate)
```

Data per dungeon: `Dungeons/Catalog.cs` (rooms, trails with length/drop/flags, side rooms). Engine: `Dungeons/DungeonModel.cs`
(builder), `Grotto/GrottoLayout.cs` (heights, monster markers, gates, AutoRun guide points, 40-stud gap check, JSON),
`Grotto/GrottoRender.cs` (picture + side view). Per dungeon `out-dungeons/<key>/`: `Z<n>-Rec|Alt.json/.svg/.png`,
`SUMMARY.md`, sheet. Progress: `PROGRESS.md`.

The folders `out/` (first neutral test) and `out-grotto/` (23 Nov Grotto candidates) are superseded and kept only for history.

---

## Older notes

Makes dungeon **layout concepts** for the Roblox co-op auto dungeon game. Concept only: no Roblox or game code here.

Run (needs the .NET 8 SDK; installed per-user at `~/.dotnet`):

```bash
export PATH=$HOME/.dotnet:$PATH
dotnet run -c Release -- out 4     # 4 candidates per zone -> out/Z<zone>-<A..D>.json/.svg
./make-pictures.sh                 # PNGs + one contact sheet per zone (needs Google Chrome)
```

Files: `Rules.cs` (our numbers), `Templates.cs` (room shapes), `ZoneGraph.cs` (the story of one zone), `Check.cs` (re-checks rules, rejects bad layouts), `ZoneLayout.cs` (studs, door kinds, ramp heights, JSON), `SvgRender.cs` (the picture).

Rules baked in: 1 cell = 24 studs (trail width); arenas <= 5 cells = 120 studs (limit 140); boss 7x7 = 168 studs; every room is entered through its south door and left through north doors; unconnected rooms never touch; trails are ramps (<= 0.15 slope, limit 0.2); 4 fights + 1-2 side rooms per zone; zones 1-2 end in an exit pad, zone 3 in the boss room.

JSON: `x` = east, `z` = south (studs, from the layout's top-left), `floorYEntry/Exit` = height in studs relative to zone start, `doors[].kind` = `open`, `gate-out`/`gate-in` (fight room locks until cleared), `secret`, `boss-gate`.
Change the seed range in `Program.cs` or the side-room variants in `ZoneGraph.cs` to get other candidates.

## Sunken Grotto batch (dungeon 2)

Built from `docs/DUNGEON-SUNKEN-GROTTO-CONCEPT.md` in the game repo (read only). Code in `Grotto/`.

```bash
export PATH=$HOME/.dotnet:$PATH
dotnet run -c Release -- grotto out-grotto 4   # 4 candidates (A-D) per zone -> out-grotto/Z<zone>-<A..D>.json/.svg
./make-grotto-pictures.sh                      # PNGs + SunkenGrotto-Zone<N>-candidates.png contact sheets
```

- Winding trails are generated (random self-avoiding walks, never more than 3 cells straight; the Chain Bridge ends in a straight 5-cell run).
- Owner rule (23 Nov): no spiral, no stacked or overlapping levels, no bridge over a room. Height only steps DOWN along the route, on the trails between rooms (12-stud stair flights over 3 cells, slope 0.17; Glass Way and Chain Bridge are ramps; the water lift is a short 3-cell shaft between two neighbouring rooms).
- `GZone.Violation()` rejects any layout where two areas are closer than 40 studs across a height drop (the draining basin inside the Sluice Chamber is exempt). Rooms are also never allowed to touch unless connected.
- Set pieces kept: sluice valves + flooded trails + draining basin (zone 1), waterfall beside the Cascade Stair + plunge-pool landing + water lift (zone 2), Chain Bridge, Glass Way, lanterns, divers, round Hydra cave (zone 3).
- Variants: B and D add one extra optional room.
- JSON `parts[]`: cells with x/z/y and kind (floor, stairs, flooded, basin, glass, bridge, water, rock), `centerline` (smooth path to build), `features` (valves, divers, lanterns, siren pools, eel holes...), `doors[]` with kind, `routeProfile` for the side view.
