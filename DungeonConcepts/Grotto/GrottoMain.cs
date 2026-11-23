using System.Text.Json;
using MPewsey.Common.Random;
using MPewsey.ManiaMap;
using MPewsey.ManiaMap.Generators;

namespace Grotto;

public static class Main2
{
    // dotnet run -c Release -- grotto <outDir> [candidatesPerZone]
    public static void Run(string[] a)
    {
        string outDir = a.Length > 0 ? a[0] : "out-grotto"; int per = a.Length > 1 ? int.Parse(a[1]) : 4;
        Directory.CreateDirectory(outDir);
        foreach (int zone in new[] { 1, 2, 3 })
            for (int v = 0; v < per; v++)
            {
                GZone found = null; int tries = 0;
                for (int seed = zone * 1000 + v * 100 + 1; seed < zone * 1000 + v * 100 + 80 && found == null; seed++)
                {
                    tries++;
                    ZoneSpec spec;
                    try { spec = Zones.Build(zone, v, seed); } catch (Exception ex) { Console.WriteLine($"  build {seed}: {ex.Message}"); continue; }
                    Layout layout = null;
                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(12));
                    try { layout = new LayoutGenerator(maxRebases: 80).Generate(zone * 10 + v, spec.Graph, spec.Groups, new RandomSeed(seed), null, cts.Token); } catch (Exception ex) { Console.WriteLine($"  gen {seed}: {ex.GetType().Name} {ex.Message}"); }
                    if (layout == null) { Console.WriteLine($"  seed {seed}: no layout"); continue; }
                    if (!Check.AllRulesOk(layout, out var why)) { Console.WriteLine($"  seed {seed} rejected: {why}"); continue; }
                    var gz = new GZone(layout, spec, $"Z{zone}-{spec.Variant}", seed);
                    var bad = gz.Violation(); if (bad != null) { Console.WriteLine($"  seed {seed} rejected: {bad}"); continue; }
                    found = gz;
                }
                string id = $"Z{zone}-{"ABCD"[v]}";
                if (found == null) { Console.WriteLine($"{id}: FAILED after {tries} seeds"); continue; }
                File.WriteAllText(Path.Combine(outDir, id + ".json"), JsonSerializer.Serialize(found.ToJson(), new JsonSerializerOptions { WriteIndented = true }));
                File.WriteAllText(Path.Combine(outDir, id + ".svg"), Render.Svg(found));
                Console.WriteLine($"{id}: seed {found.Seed}, {found.Width}x{found.Depth} cells, route {found.RouteLen:0} studs");
            }
    }
}
