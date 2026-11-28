using System.Text;
using System.Text.Json;
using MPewsey.Common.Random;
using MPewsey.ManiaMap;
using MPewsey.ManiaMap.Generators;
using MPewsey.ManiaMap.Graphs;

if (args.Length > 0 && args[0] == "dungeons") { Dungeons.DungeonMain.Run(args.Skip(1).ToArray()); return; }
if (args.Length > 0 && args[0] == "grotto") { Grotto.Main2.Run(args.Skip(1).ToArray()); return; }
// Usage: dotnet run -c Release -- <outputDir> [candidatesPerZone]
var outDir = args.Length > 0 ? args[0] : "out";
int perZone = args.Length > 1 ? int.Parse(args[1]) : 4;
Directory.CreateDirectory(outDir);
var groups = Templates.Build();
var summary = new List<object>();

string[] variantNames = { "A", "B", "C", "D" };
for (int zone = 1; zone <= Rules.ZoneCount; zone++)
{
    for (int v = 0; v < perZone; v++)
    {
        Layout layout = null; int seedUsed = 0;
        for (int seed = zone * 1000 + v * 100 + 1; seed < zone * 1000 + v * 100 + 60 && layout == null; seed++)
        {
            var graph = ZoneGraph.Build(zone, v);
            var gen = new LayoutGenerator(maxRebases: 60);
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            try { layout = gen.Generate(zone * 10 + v, graph, groups, new RandomSeed(seed), null, cts.Token); }
            catch (Exception ex) { if (seed % 20 == 1) Console.WriteLine("  " + ex.GetType().Name + ": " + ex.Message); layout = null; }
            if (layout == null && seed % 20 == 1) Console.WriteLine($"  seed {seed}: generator returned nothing");
            if (layout != null && !Check.AllRulesOk(layout, out var why)) { Console.WriteLine($"  seed {seed} rejected: {why}"); layout = null; }
            if (layout != null) seedUsed = seed;
        }
        var id = $"Z{zone}-{variantNames[v]}";
        if (layout == null) { Console.WriteLine($"{id}: no layout found"); continue; }
        var zl = new ZoneLayout(layout, zone, id, seedUsed);
        File.WriteAllText(Path.Combine(outDir, id + ".json"), JsonSerializer.Serialize(zl.ToJson(), new JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllText(Path.Combine(outDir, id + ".svg"), SvgRender.Render(zl));
        Console.WriteLine($"{id}: seed {seedUsed}, {zl.Rooms.Count} rooms, {zl.Width}x{zl.Depth} cells");
        summary.Add(new { id, zone, seed = seedUsed, rooms = zl.Rooms.Count });
    }
}
File.WriteAllText(Path.Combine(outDir, "index.json"), JsonSerializer.Serialize(summary, new JsonSerializerOptions { WriteIndented = true }));
