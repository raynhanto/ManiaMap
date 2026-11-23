# Dungeon concepts (ManiaMap generator)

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
