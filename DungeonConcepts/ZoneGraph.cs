using MPewsey.ManiaMap;
using MPewsey.ManiaMap.Graphs;

// The "story" of one zone: Start -> 4 fights -> Exit pad (or Boss in the last zone), trails between,
// plus 1-2 side rooms that hang off a fight room. `variant` picks where the side rooms hang.
public static class ZoneGraph
{
    // (parentFight 1-4, "Secret"/"Optional")
    static readonly (int, string)[][] Variants =
    {
        new[] { (2, "Secret") },
        new[] { (1, "Optional"), (3, "Secret") },
        new[] { (3, "Optional") },
        new[] { (1, "Secret"), (4, "Optional") },
    };

    static LayoutNode Node(LayoutGraph g, int id, string name, string type, string group)
    {
        var n = g.AddNode(id); n.Name = name; n.TemplateGroup = group; n.AddTag(type); return n;
    }
    static void Link(LayoutGraph g, int a, int b, string name, string type)
    {
        var e = g.AddEdge(a, b);
        e.Name = name; e.TemplateGroup = "Trail"; e.RoomChance = 1; e.RequireRoom = true;
        e.Direction = EdgeDirection.ForwardFlexible; e.AddTag(type);
    }

    public static LayoutGraph Build(int zone, int variant)
    {
        var g = new LayoutGraph(zone * 10 + variant, $"Zone{zone}-{variant}");
        string z = $"Z{zone}";
        Node(g, 0, $"{z} Start", "start", "Start");
        for (int i = 1; i <= Rules.FightRoomsPerZone; i++) Node(g, i, $"{z} Fight {i}", "arena", "Arena");
        bool last = zone == Rules.ZoneCount;
        Node(g, 5, last ? $"{z} Boss" : $"{z} Exit pad", last ? "boss" : "exit", last ? "Boss" : "Exit");
        Link(g, 0, 1, $"{z} Trail S-1", "trail");
        for (int i = 1; i < 4; i++) Link(g, i, i + 1, $"{z} Trail {i}-{i + 1}", "trail");
        Link(g, 4, 5, last ? $"{z} Trail 4-Boss" : $"{z} Trail 4-Exit", "trail");
        int next = 10;
        foreach (var (parent, kind) in Variants[variant % Variants.Length])
        {
            Node(g, next, $"{z} {kind} (off Fight {parent})", kind.ToLower(), kind);
            Link(g, parent, next, $"{z} Trail to {kind}", kind == "Secret" ? "secret-trail" : "trail");
            next++;
        }
        return g;
    }
}
