using Grotto;
using MPewsey.ManiaMap;
using MPewsey.ManiaMap.Graphs;

namespace Dungeons;

// Compact dungeon data. One engine (Grotto.GZone + Render) turns it into layouts.
public record R(string Name, string Kind, string Monsters = "", string[] Feats = null, string Group = null, double ExitDrop = 0);
// Trail between room i and i+1. Drop = studs down (0, 12 or 24). Flags: gated:<label>, bridge, glass, lift, flooded, ramp, nopacks
public record T(int Len, int Drop = 0, string Name = "", string[] Feats = null, string Flags = "");
public record Side(int Parent, string Name, string Kind, string Monsters = "", string[] Feats = null, int Len = 4);

public class ZoneDef
{
    public string Title = "", Feel = "", Interaction = "";
    public double StartY;
    public List<R> Rooms = new(); public List<T> Trails = new();
    public List<Side> Sides = new(); public List<Side> AltSides;   // AltSides: side-room setup used by the alternate (null = same)
    public string Bg = null, BgLabel = null;
}

public class DungeonDef
{
    public int Number; public string Key = "", Name = "", Theme = "", Boss = "", MiniBoss = "", Hazards = "", Twist = "", Source = "", Notes = "";
    public string Bg = "#2A3A44", BgLabel = "solid rock between areas";
    public List<ZoneDef> Zones = new();
    public bool PlaceholderNames;
    public double RouteMin = 950, RouteMax = 1350; // walking route per zone, studs
}

public static class Builder
{
    static string GroupFor(R r) => r.Group ?? r.Kind switch { "start" => "Start", "exit" => "Exit", "junction" => "Junction", "boss" => "Boss", "event" => "Arena5", _ => "Arena" };
    static string Type(R r) => r.Kind switch { "start" => "start", "exit" => "exit", "junction" => "junction", "boss" => "boss", "event" => "event", _ => "arena" };

    public static ZoneSpec Build(DungeonDef d, int zi, bool alt, int seed)
    {
        var zd = d.Zones[zi];
        var rnd = new Random(seed * 7919 + zi * 31 + d.Number);
        var z = new ZoneSpec { Zone = zi + 1, Variant = alt ? "Alt" : "Rec", Dungeon = d.Name, Title = $"Zone {zi + 1}: {zd.Title}", Feel = zd.Feel, Interaction = zd.Interaction, Role = alt ? "Alternate" : "Recommended" };
        z.Bg = zd.Bg ?? d.Bg; z.BgLabel = zd.BgLabel ?? d.BgLabel;
        z.Graph = new LayoutGraph(d.Number * 100 + zi * 10 + (alt ? 1 : 0), $"{d.Key}-{zi + 1}");
        Zones.CommonRooms(z.Groups);
        if (zd.Rooms.Any(r => r.Kind == "boss")) z.Groups.Add("Boss", Tpl.BossRound(9));
        var sides = alt && zd.AltSides != null ? zd.AltSides : zd.Sides;
        // trail template pools
        string Key(T t) => t.Flags.Contains("lift") ? $"Lift{t.Len}" : t.Flags.Contains("bridge") ? $"B{t.Len}" : $"S{t.Len}";
        var made = new HashSet<string>();
        void Need(string key, int len)
        {
            if (!made.Add(key)) return;
            if (key.StartsWith("Lift")) z.Groups.Add(key, Tpl.LiftShaft(len));
            else if (key.StartsWith("B")) Zones.AddTrails(z.Groups, rnd, key, 'S', len, Math.Max(3, len / 2));
            else Zones.AddTrails(z.Groups, rnd, key, 'S', len);
        }
        foreach (var t in zd.Trails) Need(Key(t), t.Len);
        foreach (var s in sides) Need($"S{s.Len}", s.Len);
        // rooms
        double y = zd.StartY; var ys = new double[zd.Rooms.Count];
        for (int i = 0; i < zd.Rooms.Count; i++)
        {
            var r = zd.Rooms[i]; ys[i] = y;
            var feats = new List<string>();
            if (!string.IsNullOrEmpty(r.Monsters)) feats.Add("group:" + r.Monsters);
            if (r.Feats != null) feats.AddRange(r.Feats);
            if (i == zd.Rooms.Count - 1) feats.Add("pad");
            double? exitY = r.ExitDrop != 0 ? y - r.ExitDrop : null;
            var n = Zones.N(z, i, r.Name, Type(r), GroupFor(r), y, exitY, feats.ToArray());
            n.Monsters = r.Monsters;
            if (i < zd.Trails.Count) y = (exitY ?? y) - zd.Trails[i].Drop;
        }
        for (int i = 0; i < zd.Trails.Count; i++)
        {
            var t = zd.Trails[i];
            var e = Zones.E(z, i, i + 1, string.IsNullOrEmpty(t.Name) ? $"Trail {(char)('A' + i)}" : t.Name, "trail", Key(t), t.Feats ?? Array.Empty<string>());
            foreach (var f in t.Flags.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                var kv = f.Split(':', 2);
                switch (kv[0].Trim())
                {
                    case "gated": e.Gated = true; e.GateLabel = kv.Length > 1 ? kv[1] : "gate opens after the objective"; break;
                    case "flooded": e.Flooded = true; break;
                    case "bridge": e.Bridge = true; e.Ramp = true; break;
                    case "glass": e.Glass = true; e.Ramp = true; break;
                    case "ramp": e.Ramp = true; break;
                    case "lift": e.Lift = true; e.NoPacks = true; break;
                    case "nopacks": e.NoPacks = true; break;
                }
            }
        }
        int sid = 10;
        foreach (var s in sides)
        {
            var feats = new List<string>();
            if (!string.IsNullOrEmpty(s.Monsters)) feats.Add("group:" + s.Monsters);
            if (s.Feats != null) feats.AddRange(s.Feats);
            var py = zd.Rooms[s.Parent].ExitDrop != 0 ? ys[s.Parent] - zd.Rooms[s.Parent].ExitDrop : ys[s.Parent];
            Zones.N(z, sid, s.Name, s.Kind, s.Kind == "secret" ? "Secret" : "Optional", py, null, feats.ToArray()).Monsters = s.Monsters;
            var e = Zones.E(z, s.Parent, sid, s.Kind == "secret" ? $"Hidden way to {s.Name}" : $"Side trail to {s.Name}", s.Kind == "secret" ? "secret-trail" : "trail", $"S{s.Len}");
            if (s.Kind == "secret") e.NoPacks = true;
            sid++;
        }
        z.MainRoute = Enumerable.Range(0, zd.Rooms.Count).ToList();
        return z;
    }
}
