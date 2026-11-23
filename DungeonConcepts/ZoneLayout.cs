using MPewsey.ManiaMap;

public class PRoom
{
    public string Uid, Name, Type, Template;
    public int Row, Col, Rows, Cols;           // cell units in layout (north = smaller row)
    public List<(int r, int c)> Cells = new();
    public double ElevEntry, ElevExit;
}
public class PDoor { public string From, To, Kind; public double X1, Z1, X2, Z2; public string Dir1, Dir2;  }

// A generated layout, turned into plain rooms/doors in studs, with elevation and door kinds added.
public class ZoneLayout
{
    public string Id; public int Zone, Seed;
    public int MinRow, MinCol, Width, Depth;
    public List<PRoom> Rooms = new();
    public List<PDoor> Doors = new();
    const int S = Rules.CellStuds;

    public ZoneLayout(Layout layout, int zone, string id, int seed)
    {
        Id = id; Zone = zone; Seed = seed;
        foreach (var room in layout.Rooms.Values)
        {
            var pr = new PRoom { Uid = room.Id.ToString(), Name = room.Name, Type = room.Tags.FirstOrDefault() ?? "room", Template = room.Template.Name };
            pr.Row = room.Position.X; pr.Col = room.Position.Y;
            var cells = room.Template.Cells;
            pr.Rows = cells.Rows; pr.Cols = cells.Columns;
            for (int i = 0; i < cells.Rows; i++) for (int j = 0; j < cells.Columns; j++)
                if (cells[i, j] != null) pr.Cells.Add((pr.Row + i, pr.Col + j));
            Rooms.Add(pr);
        }
        MinRow = Rooms.Min(r => r.Cells.Min(c => c.r)); MinCol = Rooms.Min(r => r.Cells.Min(c => c.c));
        Width = Rooms.Max(r => r.Cells.Max(c => c.c)) - MinCol + 1; Depth = Rooms.Max(r => r.Cells.Max(c => c.r)) - MinRow + 1;
        var byUid = Rooms.ToDictionary(r => r.Uid);
        foreach (var dc in layout.DoorConnections.Values)
        {
            // walking direction: leave through the North door, arrive through the South door
            bool swap = dc.FromDoor.Direction == DoorDirection.South;
            var fd = swap ? dc.ToDoor : dc.FromDoor; var td = swap ? dc.FromDoor : dc.ToDoor;
            var d = new PDoor { From = (swap ? dc.ToRoom : dc.FromRoom).ToString(), To = (swap ? dc.FromRoom : dc.ToRoom).ToString() };
            (d.X1, d.Z1) = Point(fd, byUid[d.From]); (d.X2, d.Z2) = Point(td, byUid[d.To]);
            d.Dir1 = fd.Direction.ToString(); d.Dir2 = td.Direction.ToString();
            
            string a = byUid[d.From].Type, b = byUid[d.To].Type;
            d.Kind = (a, b) switch
            {
                (_, "secret") or ("secret", _) or (_, "secret-trail") or ("secret-trail", _) => "secret",
                (_, "boss") or ("boss", _) => "boss-gate",
                ("arena", _) or (_, "arena") => (a == "arena" ? "gate-out" : "gate-in"), // fight rooms lock until cleared
                _ => "open",
            };
            Doors.Add(d);
        }
        AssignElevation(byUid);
    }

    (double, double) Point(DoorPosition p, PRoom room)
    {
        // ManiaMap stores door cells relative to their room
        double x = (room.Col + p.Position.Y - MinCol + 0.5) * S, z = (room.Row + p.Position.X - MinRow + 0.5) * S;
        switch (p.Direction)
        {
            case DoorDirection.North: z -= S / 2.0; break;
            case DoorDirection.South: z += S / 2.0; break;
            case DoorDirection.East: x += S / 2.0; break;
            case DoorDirection.West: x -= S / 2.0; break;
        }
        return (x, z);
    }

    // Rooms are flat. Trails are ramps (rise chosen by seed, always <= 0.15 slope, under the 0.2 limit).
    void AssignElevation(Dictionary<string, PRoom> byUid)
    {
        var rnd = new Random(Seed * 31 + Zone);
        var start = Rooms.First(r => r.Type == "start");
        var seen = new HashSet<string> { start.Uid };
        var queue = new Queue<PRoom>(); start.ElevEntry = start.ElevExit = 0; queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            foreach (var d in Doors.Where(d => d.From == cur.Uid))
            {
                var next = byUid[d.To]; if (!seen.Add(next.Uid)) continue;
                next.ElevEntry = cur.ElevExit;
                if (next.Type.EndsWith("trail") || next.Type == "trail")
                {
                    double len = next.Cells.Count * S, maxRise = Math.Floor(0.15 * len / 2) * 2;
                    double[] opts = { 0, 0, 4, 6, 8, -4, -6, 10, -8 };
                    double rise = opts[rnd.Next(opts.Length)];
                    rise = Math.Clamp(rise, -maxRise, maxRise);
                    if (next.ElevEntry + rise < 0) rise = Math.Abs(rise);
                    next.ElevExit = next.ElevEntry + rise;
                }
                else next.ElevExit = next.ElevEntry;
                queue.Enqueue(next);
            }
        }
    }

    public object ToJson() => new
    {
        id = Id, zone = Zone, seed = Seed, cellStuds = S,
        note = "x = east, z = south, in studs from the top-left of the layout. Rooms are entered through their south door. y = floor height in studs (relative to zone start).",
        size = new { widthStuds = Width * S, depthStuds = Depth * S },
        rooms = Rooms.Select(r =>
        {
            double len = r.Cells.Count * S;
            bool trail = r.Type.EndsWith("trail") || r.Type == "trail";
            return new
            {
                id = r.Uid, name = r.Name, type = r.Type, template = r.Template,
                x = (r.Cells.Min(c => c.c) - MinCol) * S, z = (r.Cells.Min(c => c.r) - MinRow) * S,
                widthStuds = (r.Cells.Max(c => c.c) - r.Cells.Min(c => c.c) + 1) * S,
                depthStuds = (r.Cells.Max(c => c.r) - r.Cells.Min(c => c.r) + 1) * S,
                floorYEntry = r.ElevEntry, floorYExit = r.ElevExit,
                rampSlope = trail ? Math.Round(Math.Abs(r.ElevExit - r.ElevEntry) / len, 3) : 0,
                cells = r.Cells.Select(c => new { x = (c.c - MinCol) * S, z = (c.r - MinRow) * S }).ToList(),
            };
        }),
        doors = Doors.Select(d => new
        {
            from = d.From, to = d.To, kind = d.Kind,
            fromPoint = new { x = d.X1, z = d.Z1, side = d.Dir1 }, toPoint = new { x = d.X2, z = d.Z2, side = d.Dir2 },
        }),
        start = Rooms.First(r => r.Type == "start").Uid,
        exit = Rooms.FirstOrDefault(r => r.Type == "exit")?.Uid,
        boss = Rooms.FirstOrDefault(r => r.Type == "boss")?.Uid,
    };
}
