using MPewsey.ManiaMap;
using MPewsey.ManiaMap.Graphs;

namespace Grotto;

public class NodeSpec { public int Id; public string Name = "", Type = "", Group = "", Monsters = ""; public double Y; public double? ExitY; public List<string> Feat = new(); }
public class EdgeSpec { public int From, To; public string Name = "", Type = "trail", Group = ""; public bool Ramp, Flooded, Glass, Bridge, Lift, Gated; public string GateLabel = ""; public bool NoPacks; public List<string> Feat = new(); }

public class ZoneSpec
{
    public int Zone; public string Title = "", Theme = "";
    public LayoutGraph Graph;
    public Dictionary<int, NodeSpec> Nodes = new();
    public List<EdgeSpec> Edges = new();
    public List<int> MainRoute = new();                 // node ids in walking order
    public TemplateGroups Groups = new();
    public string Variant = "";
    public string Dungeon = "Sunken Grotto", Feel = "", Interaction = "", Role = "", Bg = "#1b5767", BgLabel = "deep water around everything";
}

public static class Zones
{
    const int Pool = 5; // trail templates per length class

    public static void AddTrails(TemplateGroups g, Random rnd, string group, char side, int len, int tail = 0)
    {
        for (int i = 0; i < Pool; i++) g.Add(group, Tpl.Trail(rnd, side, len, tail, $"Trail {group} #{i + 1}"));
    }

    public static void CommonRooms(TemplateGroups g)
    {
        g.Add("Arena", Tpl.Room("Arena 4x4", 4, 4, true, true));
        g.Add("Arena", Tpl.Room("Arena 5x5", 5, 5, true, true));
        g.Add("Arena", Tpl.Room("Arena 4x5", 4, 5, true, true));
        g.Add("Arena", Tpl.Room("Arena 5x4", 5, 4, true, true));
        g.Add("Arena5", Tpl.Room("Arena 5x5 big", 5, 5, true, true));
        g.Add("Start", Tpl.Room("Start 3x3", 3, 3, true, false));
        g.Add("Exit", Tpl.Room("Exit pad 3x3", 3, 3, false, false));
        g.Add("Junction", Tpl.Room("Fork 2x3", 2, 3, true, true));
        g.Add("Secret", Tpl.Room("Secret 2x2", 2, 2, false, false));
        g.Add("Secret", Tpl.Room("Secret 2x3", 2, 3, false, false));
        g.Add("Optional", Tpl.Room("Optional 3x3", 3, 3, false, false));
        g.Add("Optional", Tpl.Room("Optional 3x4", 3, 4, false, false));
    }

    public static NodeSpec N(ZoneSpec z, int id, string name, string type, string group, double y, double? exitY = null, params string[] feat)
    {
        var n = new NodeSpec { Id = id, Name = name, Type = type, Group = group, Y = y, ExitY = exitY, Feat = feat.ToList() };
        z.Nodes[id] = n;
        var ln = z.Graph.AddNode(id); ln.Name = name; ln.TemplateGroup = group; ln.AddTag(type);
        return n;
    }
    public static EdgeSpec E(ZoneSpec z, int a, int b, string name, string type, string group, params string[] feat)
    {
        var e = new EdgeSpec { From = a, To = b, Name = name, Type = type, Group = group, Feat = feat.ToList() };
        z.Edges.Add(e);
        var le = z.Graph.AddEdge(a, b); le.Name = name; le.TemplateGroup = group; le.RoomChance = 1; le.RequireRoom = true;
        le.Direction = EdgeDirection.ForwardFlexible; le.AddTag(type);
        return e;
    }

    public static ZoneSpec Build(int zone, int variant, int seed)
    {
        var rnd = new Random(seed * 7919 + zone);
        var z = new ZoneSpec { Zone = zone, Variant = "ABCD"[variant].ToString() };
        z.Graph = new LayoutGraph(zone * 10 + variant, $"Grotto{zone}-{z.Variant}");
        CommonRooms(z.Groups);
        bool extra = variant == 1 || variant == 3;
        bool mirror = variant == 1 || variant == 3;
        switch (zone)
        {
            case 1:
                z.Title = "Zone 1: Drained Caves (Sunlit Grotto)"; z.Theme = "sunlit";
                AddTrails(z.Groups, rnd, "S18", 'S', 18); AddTrails(z.Groups, rnd, "S13", 'S', 13);
                AddTrails(z.Groups, rnd, "S9", 'S', 9); AddTrails(z.Groups, rnd, "S5", 'S', 5);
                N(z, 0, "1-01 Harbour Steps", "start", "Start", 96);
                N(z, 1, "1-02 Tidepool Cave", "arena", "Arena", 84, null, "puddles");
                N(z, 2, "Shell Fork", "junction", "Junction", 72);
                N(z, 3, "1-03 Valve Gallery", "arena", "Arena", 72, null, "valve:1", "eel-lane");
                N(z, 4, "1-04 Kelp Grotto", "arena", "Arena", 72, null, "valve:2", "kelp");
                N(z, 5, "1-05 Sluice Chamber", "arena", "Arena5", 72, 60, "valve:3", "drain");
                N(z, 6, "Advance pad", "exit", "Exit", 60);
                E(z, 0, 1, "Trail A (Quay Stair)", "trail", "S18", "pools:1", "eel");
                E(z, 1, 2, "Trail B1 (Sea Stair)", "trail", "S9", "pools:1", "eel");
                E(z, 2, 3, "Trail B2", "trail", "S9");
                E(z, 3, 4, "Trail C (flooded until valve 1)", "trail", "S13", "pools:1").Flooded = true;
                E(z, 4, 5, "Trail D (flooded until valve 2)", "trail", "S9").Flooded = true;
                E(z, 5, 6, "Basin stair", "trail", "S5");
                N(z, 10, "1-S1 Hermit's Nook (secret)", "secret", "Secret", 72);
                E(z, 2, 10, "Cracked-shell passage", "secret-trail", "S5");
                if (variant == 1) { N(z, 11, "Extra: Shell Shrine (optional)", "optional", "Optional", 84); E(z, 1, 11, "Trail to Shell Shrine", "trail", "S5"); }
                if (variant == 3) { N(z, 11, "Extra: Kelp Cache (optional)", "optional", "Optional", 72); E(z, 4, 11, "Trail to Kelp Cache", "trail", "S5"); }
                z.MainRoute = new() { 0, 1, 2, 3, 4, 5, 6 };
                break;
            case 2:
                z.Title = "Zone 2: Pearl Shrine (Drowned Town)"; z.Theme = "town";
                AddTrails(z.Groups, rnd, "S13", 'S', 13); AddTrails(z.Groups, rnd, "S9", 'S', 9); AddTrails(z.Groups, rnd, "S5", 'S', 5); AddTrails(z.Groups, rnd, "S18", 'S', 18);
                z.Groups.Add("Lift3", Tpl.LiftShaft(3));
                N(z, 0, "2-01 Drained Hall", "start", "Start", 72);
                N(z, 1, "2-02 Coral Plaza (in a pit)", "arena", "Arena", 48);
                N(z, 2, "Cascade Rim", "junction", "Junction", 48, null, "waterfall-view");
                N(z, 6, "2-03 Plunge Pool Landing", "arena", "Arena", 36, null, "plunge-pool", "perch:2");
                N(z, 3, "2-04 Lens Vault", "arena", "Arena", 24, null, "tide-lens");
                N(z, 4, "2-05 Pearl Shrine", "arena", "Arena5", 24, null, "shrine", "mini-boss");
                N(z, 5, "Advance pad", "exit", "Exit", 24);
                E(z, 0, 1, "Grand Stair", "trail", "S13");
                E(z, 1, 2, "Trail F", "trail", "S9", "pools:1");
                E(z, 2, 6, "Cascade Stair (beside the waterfall)", "trail", "S18", "waterfall", "pools:1");
                E(z, 6, 3, "Water lift", "trail", "Lift3").Lift = true;
                E(z, 3, 4, "Trail to Shrine", "trail", "S5");
                E(z, 4, 5, "Shrine exit", "trail", "S5");
                N(z, 10, "2-S1 Pearl Diver's Grave (secret)", "secret", "Secret", 48);
                E(z, 2, 10, "Passage behind the waterfall", "secret-trail", "S5");
                if (variant == 1) { N(z, 11, "Extra: Coral Garden (optional)", "optional", "Optional", 24); E(z, 3, 11, "Trail to Coral Garden", "trail", "S5"); }
                if (variant == 3) { N(z, 11, "Extra: Drowned House Cache (optional)", "optional", "Optional", 48); E(z, 1, 11, "Trail to House Cache", "trail", "S5"); }
                z.MainRoute = new() { 0, 1, 2, 6, 3, 4, 5 };
                break;
            default:
                z.Title = "Zone 3: Shipwreck Halls (Siren Deep)"; z.Theme = "deep";
                z.Groups.Add("Boss", Tpl.BossRound(11));
                AddTrails(z.Groups, rnd, "S18", 'S', 18); AddTrails(z.Groups, rnd, "S13", 'S', 13);
                AddTrails(z.Groups, rnd, "S9", 'S', 9); AddTrails(z.Groups, rnd, "S5", 'S', 5);
                AddTrails(z.Groups, rnd, "B16", 'S', 16, 5);
                N(z, 0, "3-01 Hull Breach", "start", "Start", 24);
                N(z, 1, "3-02 Cargo Hold", "arena", "Arena", 12, null, "pearl-siren", "lantern:2");
                N(z, 2, "3-03 Captain's Deck", "arena", "Arena", 12, null, "diver:1");
                N(z, 3, "3-04 Flooded Gun Deck", "arena", "Arena", 0, null, "diver:2", "eel-lane");
                N(z, 4, "3-05 Siren Hall (Keel Gate)", "arena", "Arena5", 0, null, "diver:3", "lantern:3", "siren-queen");
                N(z, 5, "B-01 Hydra Lair (boss + exit pad)", "boss", "Boss", -12, null, "hydra-pool", "valves:4", "exit-pad");
                E(z, 0, 1, "Trail H (ship stairs)", "trail", "S18");
                E(z, 1, 2, "Trail I", "trail", "S9", "lantern:1");
                E(z, 2, 3, "Trail J (Chain Bridge)", "trail", "B16").Bridge = true;
                E(z, 3, 4, "Trail K", "trail", "S13", "pools:1", "lantern:1");
                var gw = E(z, 4, 5, "Glass Way (air tunnel)", "trail", "S13"); gw.Glass = true; gw.Ramp = true;
                z.Edges.First(e => e.Name.StartsWith("Trail J")).Ramp = true;
                N(z, 10, "3-T1 Captain's Strongbox (optional)", "optional", "Optional", 12);
                E(z, 2, 10, "Trail to Strongbox", "trail", "S5");
                if (extra) { N(z, 11, "Extra: Diver's Stash (optional)", "optional", "Optional", 12); E(z, 1, 11, "Trail to Diver's Stash", "trail", "S5"); }
                z.MainRoute = new() { 0, 1, 2, 3, 4, 5 };
                break;
        }
        return z;
    }
}
