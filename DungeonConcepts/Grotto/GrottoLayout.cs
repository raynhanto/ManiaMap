using MPewsey.ManiaMap;

namespace Grotto;

public class GCell { public int R, C; public double H; public string Kind = "floor"; }
public class GFeat { public string Kind = "", Label = ""; public double R, C; }       // R, C in cell units (cell centre = +0.5)
public class GPart
{
    public string Name = "", Type = "", RoomId = ""; public bool Walkable = true;
    public List<GCell> Cells = new(); public List<GFeat> Feats = new();
    public List<(double r, double c)> Line = new(); // smooth centre line the Roblox path should follow (cell units)
    public bool Overlay; // drawn on top of other cells (aqueduct, tunnel)
}
public class GDoor { public string From = "", To = "", Kind = ""; public int R1, C1, R2, C2; public string D1 = "", D2 = ""; public double X1, Z1, X2, Z2; }
public class GRun { public string Name = "", Type = ""; public List<(double d, double y, bool stairs)> Pts = new(); }

public class GZone
{
    public string Id, Variant; public int Zone, Seed; public ZoneSpec Spec;
    public int MinRow, MinCol, Width, Depth;
    public List<GPart> Parts = new(); public List<GDoor> Doors = new(); public List<GRun> Route = new();
    public (double d, double y)? LiftTop, LiftBottom; public (double d0, double d1, double y)? PlazaGhost;
    public double RouteLen;
    const int S = Rules.CellStuds;
    Dictionary<string, (int r, int c, string name)> roomPos = new();

    static string NodeKey(int id) => new Uid(id).ToString();
    static string EdgeKey(int a, int b) => new Uid(a, b, 1).ToString();

    public GZone(Layout layout, ZoneSpec spec, string id, int seed)
    {
        Spec = spec; Id = id; Seed = seed; Zone = spec.Zone; Variant = spec.Variant;
        var nodeByKey = spec.Nodes.ToDictionary(n => NodeKey(n.Key), n => n.Value);
        var edgeByKey = new Dictionary<string, EdgeSpec>();
        foreach (var e in spec.Edges) { edgeByKey[EdgeKey(e.From, e.To)] = e; edgeByKey[EdgeKey(e.To, e.From)] = e; }
        // occupied cells (to find free sides for pools)
        var occ = new HashSet<(int, int)>();
        foreach (var room in layout.Rooms.Values)
            for (int i = 0; i < room.Template.Cells.Rows; i++) for (int j = 0; j < room.Template.Cells.Columns; j++)
                if (room.Template.Cells[i, j] != null) occ.Add((room.Position.X + i, room.Position.Y + j));

        double ExitY(NodeSpec n, TInfo info) => n.ExitY ?? (info.Kind == "composite" ? n.Y + info.ExitDrop : n.Y);
        var nodeInfo = new Dictionary<int, TInfo>();
        foreach (var room in layout.Rooms.Values) if (nodeByKey.TryGetValue(room.Id.ToString(), out var ns)) nodeInfo[ns.Id] = Reg.Info[room.Template.Id];

        foreach (var room in layout.Rooms.Values)
        {
            string key = room.Id.ToString(); var info = Reg.Info[room.Template.Id];
            int pr = room.Position.X, pc = room.Position.Y;
            if (nodeByKey.TryGetValue(key, out var n)) AddNode(room, n, info, pr, pc);
            else AddTrail(room, edgeByKey[key], nodeInfo, spec, info, pr, pc, occ);
        }
        MinRow = Parts.Where(p => !p.Overlay).SelectMany(p => p.Cells).Min(c => c.R); MinCol = Parts.Where(p => !p.Overlay).SelectMany(p => p.Cells).Min(c => c.C);
        Width = Parts.Where(p => !p.Overlay).SelectMany(p => p.Cells).Max(c => c.C) - MinCol + 1; Depth = Parts.Where(p => !p.Overlay).SelectMany(p => p.Cells).Max(c => c.R) - MinRow + 1;
        BuildDoors(layout, nodeByKey, edgeByKey);
        BuildRoute(layout, nodeInfo);
    }

    // ---------- rooms ----------
    void AddNode(Room room, NodeSpec n, TInfo info, int pr, int pc)
    {
        string rid = room.Id.ToString();
        if (info.Kind == "composite")
        {
            var parts = new Dictionary<string, GPart>();
            string Disp(string name) => name == "Coral Plaza" ? "2-02 Coral Plaza" : name;
            GPart Get(string name)
            {
                if (!parts.TryGetValue(name, out var p))
                {
                    p = new GPart { Name = Disp(name), RoomId = rid, Type = name switch { "Coral Plaza" => "arena", "Loop climb" => "trail", "Aqueduct" => "bridge", "Grand Cascade" => "spiral", "Exit tunnel" => "trail", _ => "water" } };
                    p.Walkable = name is not ("rock" or "Sinkhole");
                    parts[name] = p; Parts.Add(p);
                }
                return p;
            }
            var stairsAt = new HashSet<(int, int)>();
            for (int i = 0; i < info.Path.Count; i++)
            {
                double h = info.PathH[i], prev = i > 0 ? info.PathH[i - 1] : h, next = i + 1 < info.PathH.Count ? info.PathH[i + 1] : h;
                if (Math.Abs(h - prev) > 0.5 || Math.Abs(h - next) > 0.5) if (!(info.Overlay.Contains(info.Path[i]) && info.Path.LastIndexOf(info.Path[i]) == i)) stairsAt.Add(info.Path[i]);
            }
            foreach (var kv in info.PartOf)
            {
                var k = kv.Key; string kind = info.CellKind[k];
                string kk = kind == "floor" ? (stairsAt.Contains(k) ? "stairs" : "floor") : kind;
                Get(kv.Value).Cells.Add(new GCell { R = pr + k.Item1, C = pc + k.Item2, H = n.Y + info.HRel[k], Kind = kk });
            }
            foreach (var k in info.Overlay)
            {
                string ok = info.OverlayKind[k];
                if (info.PartOf[k] is "Aqueduct" or "Exit tunnel") continue; // own cell already drawn as that part
                int idx = info.Path.LastIndexOf(k);
                var p = new GPart { Name = ok == "aqueduct" ? "Aqueduct" : "Exit tunnel (under arch)", Type = ok == "aqueduct" ? "bridge" : "trail", RoomId = rid, Overlay = true };
                p.Cells.Add(new GCell { R = pr + k.Item1, C = pc + k.Item2, H = n.Y + info.PathH[idx], Kind = "overlay-" + ok });
                Parts.Add(p);
            }
            var fp = Parts.First(p => p.RoomId == rid && p.Walkable);
            fp.Line = Smooth(info.Path.Select(q => (pr + q.r + 0.5, pc + q.c + 0.5)).ToList());
            foreach (var f in info.Feats) fp.Feats.Add(new GFeat { Kind = f.kind, Label = f.label, R = pr + f.r + 0.5, C = pc + f.c + 0.5 });
            return;
        }
        var part = new GPart { Name = n.Name, Type = n.Type, RoomId = rid };
        int rows = room.Template.Cells.Rows, cols = room.Template.Cells.Columns;
        bool drain = n.Feat.Contains("drain");
        for (int i = 0; i < rows; i++) for (int j = 0; j < cols; j++)
            if (room.Template.Cells[i, j] != null)
            {
                bool basin = drain && i < 2;
                part.Cells.Add(new GCell { R = pr + i, C = pc + j, H = basin ? n.Y - 12 : n.Y, Kind = basin ? "basin" : "floor" });
            }
        Parts.Add(part);
        // set pieces inside the room
        double r0 = pr, r1 = pr + rows - 1, c0 = pc, c1 = pc + cols - 1; int slot = 0;
        (double, double) Slot(int s) => (s % 7) switch
        {
            0 => (r0 + 0.7, c0 + 0.7), 1 => (r0 + 0.7, c1 + 0.3), 2 => (r1 + 0.3, c0 + 0.7), 3 => (r1 + 0.3, c1 + 0.3),
            4 => ((r0 + r1) / 2 + 0.5, (c0 + c1) / 2 + 0.5), 5 => ((r0 + r1) / 2 + 0.5, c0 + 0.5), _ => ((r0 + r1) / 2 + 0.5, c1 + 0.5),
        };
        void Add(string kind, string label) { var (r, c) = Slot(slot++); part.Feats.Add(new GFeat { Kind = kind, Label = label, R = r, C = c }); }
        foreach (var f in n.Feat)
        {
            var bits = f.Split(':'); string a = bits[0]; string arg = bits.Length > 1 ? bits[1] : "";
            switch (a)
            {
                case "valve": Add("valve", $"Sluice valve {arg}"); break;
                case "diver": Add("diver", $"Diver {arg}"); break;
                case "lantern": for (int i = 0; i < int.Parse(arg); i++) Add("lantern", "Siren lantern"); break;
                case "siren-queen": Add("queen", "Siren Queen (elite)"); break;
                case "pearl-siren": Add("siren", "Pearl Siren intro (hull holes)"); break;
                case "tide-lens": Add("lens", "Tide Lens"); break;
                case "shrine": Add("shrine", "Pearl Shrine (rising tide)"); break;
                case "mini-boss": Add("miniboss", "Coral Crusher"); break;
                case "plunge-pool": Add("plunge-pool", "Plunge pool"); break;
                case "perch": for (int i = 0; i < int.Parse(arg); i++) Add("siren-perch", "Siren perch rock"); break;
                case "eel-lane": Add("eel", "Eel lane"); break;
                case "hydra-pool": part.Feats.Add(new GFeat { Kind = "hydra", Label = "Drowned Hydra pool", R = (r0 + r1) / 2 + 0.5, C = (c0 + c1) / 2 + 0.5 }); break;
                case "valves": for (int i = 0; i < int.Parse(arg); i++) { double ang = (i * 90 + 45) * Math.PI / 180; part.Feats.Add(new GFeat { Kind = "valve", Label = "Tide valve", R = (r0 + r1) / 2 + 0.5 + 3.9 * Math.Sin(ang), C = (c0 + c1) / 2 + 0.5 + 3.9 * Math.Cos(ang) }); } break;
                case "drain": part.Feats.Add(new GFeat { Kind = "drain", Label = "Basin drains + stair appears", R = r0 + 1.0, C = (c0 + c1) / 2 + 0.5 }); break;
            }
        }
    }

    void AddTrail(Room room, EdgeSpec e, Dictionary<int, TInfo> nodeInfo, ZoneSpec spec, TInfo info, int pr, int pc, HashSet<(int, int)> occ)
    {
        var from = spec.Nodes[e.From]; var to = spec.Nodes[e.To];
        double ys = from.ExitY ?? (nodeInfo[e.From].Kind == "composite" ? from.Y + nodeInfo[e.From].ExitDrop : from.Y), ye = to.Y;
        if (e.Type == "secret-trail") ys = from.Y;
        var path = info.Path; int n = path.Count; double drop = ys - ye;
        var hs = new double[n]; var stairs = new bool[n];
        int tailStart = n - info.Tail;
        if (e.Lift) { for (int i = 0; i < n; i++) hs[i] = ys + (ye - ys) * i / Math.Max(1, n - 1); }
        else if (e.Ramp || Math.Abs(drop % 12) > 0.01)
        {
            int a = e.Bridge ? tailStart : 0, len = n - a;
            for (int i = 0; i < n; i++) hs[i] = i < a ? ys : ys - drop * Math.Min(1.0, (i - a + 0.5) / len);
        }
        else if (Math.Abs(drop) < 0.01) { for (int i = 0; i < n; i++) hs[i] = ys; }
        else
        {
            int k = (int)Math.Round(Math.Abs(drop) / 12); double sgn = Math.Sign(drop);
            var starts = new List<int>();
            for (int j = 0; j < k; j++) { int s0 = (int)Math.Round((j + 0.5) * n / k - 1.5); s0 = Math.Clamp(s0, 0, n - 3); if (starts.Count > 0 && s0 < starts[^1] + 3) s0 = starts[^1] + 3; starts.Add(Math.Min(s0, n - 3)); }
            for (int i = 0; i < n; i++)
            {
                int done = starts.Count(s => i >= s + 3); double h = ys - sgn * 12 * done;
                for (int j = 0; j < k; j++) if (i >= starts[j] && i < starts[j] + 3) { h = ys - sgn * 12 * (j + (i - starts[j] + 0.5) / 3.0); stairs[i] = true; }
                hs[i] = h;
            }
        }
        var part = new GPart { Name = e.Name, Type = e.Type, RoomId = room.Id.ToString() };
        for (int i = 0; i < n; i++)
        {
            string kind = e.Lift ? "lift" : stairs[i] ? "stairs" : e.Glass ? "glass" : (e.Bridge && i >= tailStart) ? "bridge" : e.Flooded ? "flooded" : "floor";
            part.Cells.Add(new GCell { R = pr + path[i].r, C = pc + path[i].c, H = hs[i], Kind = kind });
        }
        // water features beside the trail
        GFeat Beside(int idx, string kind, string label)
        {
            idx = Math.Clamp(idx, 0, n - 1); int r = pr + path[idx].r, c = pc + path[idx].c;
            double fr = r + 0.5, fc = c + 0.5;
            foreach (var (dr, dc) in new[] { (0, 1), (0, -1), (1, 0), (-1, 0) })
                if (!occ.Contains((r + dr, c + dc))) { fr += dr * 0.85; fc += dc * 0.85; break; }
            return new GFeat { Kind = kind, Label = label, R = fr, C = fc };
        }
        foreach (var f in e.Feat)
        {
            var bits = f.Split(':'); int cnt = bits.Length > 1 ? int.Parse(bits[1]) : 1;
            if (bits[0] == "pools") for (int j = 0; j < cnt; j++) { int b = (int)((0.3 + 0.35 * j) * n); part.Feats.Add(Beside(b, "pool", "Siren pool")); part.Feats.Add(Beside(b + 2, "pool", "Siren pool")); }
            if (bits[0] == "waterfall") part.Feats.Add(Beside((int)(0.5 * n), "waterfall", "Waterfall"));
            if (bits[0] == "eel") part.Feats.Add(Beside((int)(0.7 * n), "eel", "Eel hole"));
            if (bits[0] == "lantern") for (int j = 0; j < cnt; j++) part.Feats.Add(Beside((int)((0.5 + 0.1 * j) * n), "lantern", "Siren lantern"));
        }
        if (e.Lift) part.Feats.Add(new GFeat { Kind = "note", Label = $"Water lift y{ys:0} to y{ye:0}", R = pr + path[n / 2].r + 0.5, C = pc + path[n / 2].c + 0.5 });
        if (e.Bridge) part.Feats.Add(new GFeat { Kind = "note", Label = "Chain Bridge (straight)", R = pr + path[tailStart].r + 0.5, C = pc + path[tailStart].c + 0.5 });
        if (e.Glass) part.Feats.Add(new GFeat { Kind = "note", Label = "Glass Way (air tunnel)", R = pr + path[n / 2].r + 0.5, C = pc + path[n / 2].c + 0.5 });
        if (e.Flooded) part.Feats.Add(new GFeat { Kind = "note", Label = "flooded until valve", R = pr + path[n / 2].r + 0.5, C = pc + path[n / 2].c + 0.5 });
        part.Line = Smooth(path.Select(q => (pr + q.r + 0.5, pc + q.c + 0.5)).ToList());
        Parts.Add(part);
    }

    static List<(double r, double c)> Smooth(List<(double r, double c)> pts)
    {
        for (int it = 0; it < 3; it++)
        {
            var o = new List<(double, double)> { pts[0] };
            for (int i = 0; i + 1 < pts.Count; i++)
            {
                var a = pts[i]; var b = pts[i + 1];
                o.Add((0.75 * a.r + 0.25 * b.r, 0.75 * a.c + 0.25 * b.c)); o.Add((0.25 * a.r + 0.75 * b.r, 0.25 * a.c + 0.75 * b.c));
            }
            o.Add(pts[^1]); pts = o;
        }
        return pts;
    }

    // ---------- separation rule ----------
    // Owner rule: no area may sit above/below another, and nothing across a height drop may be closer than 40 studs
    // (monsters on a lower level must never see or reach players on an upper level). Returns null when fine.
    public string Violation()
    {
        var cells = new List<(string part, int idx, GCell c, string room)>();
        foreach (var p in Parts.Where(p => !p.Overlay && p.Walkable))
            for (int i = 0; i < p.Cells.Count; i++) cells.Add((p.Name, i, p.Cells[i], p.RoomId));
        var links = new HashSet<(string, string)>();
        foreach (var d in Doors) { links.Add((d.From, d.To)); links.Add((d.To, d.From)); }
        for (int i = 0; i < cells.Count; i++)
            for (int j = i + 1; j < cells.Count; j++)
            {
                var a = cells[i]; var b = cells[j];
                double dist = Math.Sqrt(Math.Pow(a.c.R - b.c.R, 2) + Math.Pow(a.c.C - b.c.C, 2)) * S;
                if (dist >= 40) continue;
                if (Math.Abs(a.c.H - b.c.H) <= 6) continue;
                if (a.room == b.room && (a.c.Kind == "basin" || b.c.Kind == "basin")) continue; // the draining basin is part of its room
                if (a.part == b.part && Math.Abs(a.idx - b.idx) <= 4) continue;
                return $"{a.part} (y{a.c.H:0}) is within {dist:0} studs of {b.part} (y{b.c.H:0})";
            }
        return null;
    }

    // ---------- doors ----------
    void BuildDoors(Layout layout, Dictionary<string, NodeSpec> nodeByKey, Dictionary<string, EdgeSpec> edgeByKey)
    {
        string TypeOf(string key) => nodeByKey.TryGetValue(key, out var n) ? n.Type : edgeByKey[key].Type;
        foreach (var dc in layout.DoorConnections.Values)
        {
            bool swap = dc.FromDoor.Direction is DoorDirection.South or DoorDirection.West;
            var fd = swap ? dc.ToDoor : dc.FromDoor; var td = swap ? dc.FromDoor : dc.ToDoor;
            var fr = swap ? dc.ToRoom : dc.FromRoom; var tr = swap ? dc.FromRoom : dc.ToRoom;
            var froom = layout.Rooms[fr]; var troom = layout.Rooms[tr];
            var d = new GDoor { From = fr.ToString(), To = tr.ToString(), D1 = fd.Direction.ToString(), D2 = td.Direction.ToString() };
            d.R1 = froom.Position.X + fd.Position.X; d.C1 = froom.Position.Y + fd.Position.Y;
            d.R2 = troom.Position.X + td.Position.X; d.C2 = troom.Position.Y + td.Position.Y;
            (d.X1, d.Z1) = Pt(d.R1, d.C1, fd.Direction); (d.X2, d.Z2) = Pt(d.R2, d.C2, td.Direction);
            string a = TypeOf(d.From), b = TypeOf(d.To);
            bool flooded = (edgeByKey.TryGetValue(d.From, out var ef) && ef.Flooded) || (edgeByKey.TryGetValue(d.To, out var et) && et.Flooded);
            d.Kind = (a, b) switch
            {
                (_, "secret") or ("secret", _) or (_, "secret-trail") or ("secret-trail", _) => "secret",
                (_, "boss") => "boss-gate",
                _ when flooded => "valve-gate",
                ("arena", _) or ("plaza", _) => "gate-out",
                (_, "arena") or (_, "plaza") => "gate-in",
                _ => "open",
            };
            Doors.Add(d);
        }
    }

    // Door positions are set after bounds are known, so Pt() reads MinRow/MinCol.
    (double, double) Pt(int r, int c, DoorDirection dir)
    {
        double x = c + 0.5, z = r + 0.5;
        switch (dir) { case DoorDirection.North: z -= 0.5; break; case DoorDirection.South: z += 0.5; break; case DoorDirection.East: x += 0.5; break; case DoorDirection.West: x -= 0.5; break; }
        return ((x - MinCol) * S, (z - MinRow) * S);
    }

    // ---------- side-view route (unrolled along the walking route) ----------
    void BuildRoute(Layout layout, Dictionary<int, TInfo> nodeInfo)
    {
        double d = 0;
        var byRoom = Parts.GroupBy(p => p.RoomId).ToDictionary(g => g.Key, g => g.ToList());
        for (int i = 0; i < Spec.MainRoute.Count; i++)
        {
            int id = Spec.MainRoute[i]; var n = Spec.Nodes[id]; var info = nodeInfo[id]; string key = NodeKey(id);
            var parts = byRoom[key];
            if (info.Kind == "composite")
            {
                // follow the walking path, cut into named runs
                GRun run = null; string last = "";
                for (int k = 0; k < info.Path.Count; k++)
                {
                    var cell = info.Path[k]; string nm;
                    bool ov = info.Overlay.Contains(cell) && info.Path.LastIndexOf(cell) == k;
                    if (ov && info.OverlayKind[cell] == "aqueduct") nm = "Aqueduct";
                    else if (ov) nm = "Exit tunnel";
                    else nm = info.PartOf[cell];
                    nm = nm == "Coral Plaza" ? "2-02 Coral Plaza" : nm;
                    if (nm != last) { run = new GRun { Name = nm, Type = nm switch { "2-02 Coral Plaza" => "arena", "Aqueduct" => "bridge", "Grand Cascade" => "spiral", _ => "trail" } }; Route.Add(run); last = nm; if (k > 0) run.Pts.Add((d, n.Y + info.PathH[k - 1], false)); }
                    d += S; double y = n.Y + info.PathH[k];
                    bool st = k > 0 && Math.Abs(info.PathH[k] - info.PathH[k - 1]) > 0.5 && !ov;
                    if (nm == "Exit tunnel" && LiftBottom == null) LiftBottom = (d - S, y);
                    if (nm == "Grand Cascade" && k == 7 && LiftTop == null) LiftTop = (d - S, y);
                    run.Pts.Add((d, y, st));
                }
                if (info.Overlay.Any(o => info.OverlayKind[o] == "aqueduct"))
                {
                    var aq = Route.Last(r => r.Name == "Aqueduct"); var pl = Route.First(r => r.Name == "2-02 Coral Plaza");
                    PlazaGhost = (aq.Pts[0].d + S, aq.Pts[^1].d - S * 2, n.Y);
                }
            }
            else
            {
                var part = parts[0]; double depth = part.Cells.Max(c => c.R) - part.Cells.Min(c => c.R) + 1;
                var run = new GRun { Name = n.Name, Type = n.Type };
                double y0 = n.Y, y1 = n.ExitY ?? n.Y;
                run.Pts.Add((d, y0, false)); d += depth * S; run.Pts.Add((d, y0, false));
                if (y1 != y0) run.Pts.Add((d, y1, false));
                Route.Add(run);
            }
            if (i + 1 < Spec.MainRoute.Count)
            {
                int nxt = Spec.MainRoute[i + 1]; var e = Spec.Edges.First(x => x.From == id && x.To == nxt);
                var tp = (byRoom.TryGetValue(EdgeKey(id, nxt), out var tl) ? tl : byRoom[EdgeKey(nxt, id)])[0]; var run = new GRun { Name = e.Name, Type = "trail" };
                run.Pts.Add((d, tp.Cells[0].H, false));
                foreach (var c in tp.Cells) { d += S; run.Pts.Add((d, c.H, c.Kind == "stairs")); }
                Route.Add(run);
            }
        }
        RouteLen = d;
    }

    // ---------- JSON ----------
    public object ToJson() => new
    {
        id = Id, dungeon = "Sunken Grotto", zone = Zone, title = Spec.Title, seed = Seed, cellStuds = S,
        note = "x = east, z = south, in studs from the top-left of the layout. y = floor height in studs (the game's absolute levels). Rooms are entered through their south door; set-piece exits may be east/west.",
        size = new { widthStuds = Width * S, depthStuds = Depth * S },
        parts = Parts.Select(p => new
        {
            id = p.RoomId, name = p.Name, type = p.Type, walkable = p.Walkable, overlay = p.Overlay,
            cells = p.Cells.Select(c => new { x = (c.C - MinCol) * S, z = (c.R - MinRow) * S, y = Math.Round(c.H, 1), kind = c.Kind }),
            centerline = p.Line.Select(q => new { x = Math.Round((q.c - MinCol) * S, 1), z = Math.Round((q.r - MinRow) * S, 1) }),
            features = p.Feats.Select(f => new { kind = f.Kind, label = f.Label, x = Math.Round((f.C - MinCol) * S, 1), z = Math.Round((f.R - MinRow) * S, 1) }),
        }),
        doors = Doors.Select(d => new { from = d.From, to = d.To, kind = d.Kind, fromPoint = new { x = d.X1, z = d.Z1, side = d.D1 }, toPoint = new { x = d.X2, z = d.Z2, side = d.D2 } }),
        routeProfile = Route.Select(r => new { name = r.Name, type = r.Type, points = r.Pts.Select(q => new { distance = q.d, y = Math.Round(q.y, 1), stairs = q.stairs }) }),
        mainRoute = Spec.MainRoute.Select(i => Spec.Nodes[i].Name),
    };
}
