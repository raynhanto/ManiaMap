using System.Text;
using System.Text.Json;
using Grotto;
using MPewsey.Common.Random;
using MPewsey.ManiaMap;
using MPewsey.ManiaMap.Generators;

namespace Dungeons;

public static class DungeonMain
{

    // dotnet run -c Release -- dungeons <outRoot> [key|all]
    public static void Run(string[] a)
    {
        string outRoot = a.Length > 0 ? a[0] : "out-dungeons"; string which = a.Length > 1 ? a[1] : "all";
        foreach (var d in Catalog.All().Where(d => which == "all" || d.Key == which || d.Key.StartsWith(which)))
        {
            var dir = Path.Combine(outRoot, d.Key); if (Directory.Exists(dir)) Directory.Delete(dir, true); Directory.CreateDirectory(dir);
            var made = new List<(int zone, bool alt, GZone gz, string flag)>();
            for (int zi = 0; zi < d.Zones.Count; zi++)
                foreach (bool alt in new[] { false, true })
                {
                    var (gz, flag) = Make(d, zi, alt);
                    string id = $"Z{zi + 1}-{(alt ? "Alt" : "Rec")}";
                    if (gz == null) { Console.WriteLine($"{d.Key} {id}: FAILED"); continue; }
                    File.WriteAllText(Path.Combine(dir, id + ".json"), JsonSerializer.Serialize(gz.ToJson(), new JsonSerializerOptions { WriteIndented = true }));
                    File.WriteAllText(Path.Combine(dir, id + ".svg"), Render.Svg(gz));
                    Console.WriteLine($"{d.Key} {id}: seed {gz.Seed}, route {gz.RouteLen:0} studs, guide {gz.Guide.Count} pts {flag}");
                    made.Add((zi + 1, alt, gz, flag));
                }
            File.WriteAllText(Path.Combine(dir, "SUMMARY.md"), Summary(d, made));
        }
    }

    static (GZone, string) Make(DungeonDef d, int zi, bool alt)
    {
        var why = new Dictionary<string, int>(); void W(string k) => why[k] = why.GetValueOrDefault(k) + 1;
        double RouteMin = d.RouteMin, RouteMax = d.RouteMax; GZone best = null; double bestOff = double.MaxValue; int start = (alt ? 5000 : 1000) + d.Number * 100 + zi * 10000;
        for (int seed = start; seed < start + 4000; seed++)
        {
            if (seed >= start + 300 && best != null) break;
            var spec = Builder.Build(d, zi, alt, seed);
            Layout layout = null;
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            try { layout = new LayoutGenerator(maxRebases: 80).Generate(seed, spec.Graph, spec.Groups, new RandomSeed(seed), null, cts.Token); } catch { }
            if (layout == null) { W("no layout"); continue; }
            if (!Check.AllRulesOk(layout, out var cw)) { W(cw); continue; }
            var gz = new GZone(layout, spec, $"Z{zi + 1}-{(alt ? "Alt" : "Rec")}", seed);
            var vio = gz.Violation(); if (vio != null) { W(vio.StartsWith("trail touches") ? "trail touches itself" : "40-stud gap"); continue; }
            if (gz.RouteLen >= RouteMin && gz.RouteLen <= RouteMax) return (gz, "");
            double off = Math.Min(Math.Abs(gz.RouteLen - RouteMin), Math.Abs(gz.RouteLen - RouteMax));
            if (off < bestOff) { bestOff = off; best = gz; }
        }
        if (best == null) Console.WriteLine("   rejections: " + string.Join(", ", why.Select(k => $"{k.Key} x{k.Value}")));
        return (best, best == null ? "" : $"(route outside {RouteMin}-{RouteMax})");
    }

    static string Summary(DungeonDef d, List<(int zone, bool alt, GZone gz, string flag)> made)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"# Dungeon {d.Number}: {d.Name} - layout concepts");
        sb.AppendLine();
        sb.AppendLine($"Theme: {d.Theme}. Boss: {d.Boss}. Mini-boss: {d.MiniBoss}. Twist: {d.Twist}.");
        sb.AppendLine($"Hazards: {d.Hazards}.");
        sb.AppendLine($"Source: {d.Source}.");
        if (d.PlaceholderNames) sb.AppendLine("**Placeholders:** room names are from the Notion v1 page; the monster lists per room are placeholders (the sheet has no room tables for this dungeon yet).");
        if (!string.IsNullOrEmpty(d.Notes)) sb.AppendLine($"Notes: {d.Notes}");
        sb.AppendLine();
        sb.AppendLine("Monster codes are the sheet's (e.g. GH = Ghoul, GRB = Grave Rattlebone); waves are separated by /.");
        sb.AppendLine("Picture: `" + d.Key + "-sheet.png` (top row = recommended zones 1-3, bottom row = alternates; each with its side view). JSON per zone: `Z<n>-Rec.json` / `Z<n>-Alt.json`.");
        sb.AppendLine();
        foreach (var (zone, alt, gz, flag) in made.Where(m => !m.alt))
        {
            var zd = d.Zones[zone - 1]; var spec = gz.Spec;
            sb.AppendLine($"## Zone {zone}: {zd.Title}");
            sb.AppendLine($"Feel: {zd.Feel}. **Interaction:** {zd.Interaction}.");
            sb.AppendLine();
            sb.AppendLine($"Recommended: seed {gz.Seed}, route {gz.RouteLen:0} studs {flag}, {gz.Width * 24} x {gz.Depth * 24} studs.");
            var altz = made.FirstOrDefault(m => m.zone == zone && m.alt).gz;
            if (altz != null) sb.AppendLine($"Alternate: seed {altz.Seed}, route {altz.RouteLen:0} studs, side rooms: {string.Join(", ", altz.Spec.Nodes.Values.Where(n => n.Id >= 10).Select(n => n.Name))}.");
            sb.AppendLine();
            sb.AppendLine("| # | Room | Type | Floor y | Monster group | Set pieces |");
            sb.AppendLine("|---|---|---|---|---|---|");
            int k = 0;
            foreach (var id in spec.MainRoute)
            {
                var n = spec.Nodes[id];
                var feats = string.Join("; ", n.Feat.Where(f => !f.StartsWith("group:") && f != "pad").Select(f => f.Replace("interact:", "").Replace("hazard:", "hazard: ").Replace("elite:", "elite: ").Replace("miniboss:", "mini-boss: ").Replace("boss:", "boss: ").Replace("decor:", "")));
                if (n.Feat.Contains("pad")) feats += (feats.Length > 0 ? "; " : "") + "exit pad";
                sb.AppendLine($"| {k++} | {n.Name} | {n.Type} | {n.Y}{(n.ExitY != null ? $" (basin {n.ExitY})" : "")} | {n.Monsters.Replace("|", "/")} | {feats} |");
                var e = spec.Edges.FirstOrDefault(x => x.From == id && spec.MainRoute.Contains(x.To));
                if (e != null)
                {
                    var tp = gz.Parts.First(p => p.Name == e.Name && p.Type is "trail");
                    int packs = tp.Feats.Count(f => f.Kind == "pack");
                    string drop = Math.Abs(tp.Cells[0].H - tp.Cells[^1].H) < 0.5 ? "flat" : $"down {tp.Cells[0].H - tp.Cells[^1].H:0} studs ({(e.Lift ? "lift" : e.Ramp ? "ramp" : "stairs")})";
                    var extra = new List<string>(); if (e.Gated) extra.Add(e.GateLabel); if (e.Bridge) extra.Add("bridge"); if (e.Glass) extra.Add("air tunnel"); extra.AddRange(e.Feat.Select(f => f.Split(':', 2).Last()));
                    sb.AppendLine($"|  | -> {e.Name} | trail | {drop} | {packs} pack(s), {tp.Cells.Count * 24} studs | {string.Join("; ", extra)} |");
                }
            }
            foreach (var n in spec.Nodes.Values.Where(n => n.Id >= 10))
                sb.AppendLine($"| side | {n.Name} (off {spec.Nodes[spec.Edges.First(x => x.To == n.Id).From].Name}) | {n.Type} | {n.Y} | {n.Monsters.Replace("|", "/")} | {string.Join("; ", n.Feat.Where(f => !f.StartsWith("group:")).Select(f => f.Split(':', 2).Last()))} |");
            var feats2 = gz.Parts.SelectMany(p => p.Feats).ToList();
            sb.AppendLine();
            sb.AppendLine($"Monster zones: {feats2.Count(f => f.Kind == "group")} room groups, {feats2.Count(f => f.Kind == "pack")} trail packs (one about every 60 studs), {feats2.Count(f => f.Kind == "elite")} elite, {feats2.Count(f => f.Kind == "miniboss")} mini-boss, {feats2.Count(f => f.Kind == "boss")} boss.");
            sb.AppendLine($"Gates: {string.Join(", ", gz.Doors.GroupBy(x => x.Kind).Select(g => $"{g.Count()} {g.Key}"))}. Fight gates seal every doorway of a fight room while it fights, side-room doorways included.");
            sb.AppendLine($"AutoRun guide: {gz.Guide.Count} points ({gz.Guide.Count(g => g.Branch == "main" && g.Into != "exit")} on the main legs, {gz.Guide.Count(g => g.Into == "exit")} on the exit leg, {gz.Guide.Count(g => g.Branch != "main")} on side branches): room point, starter, every corner, bridge bank pairs; never skipped.");
            sb.AppendLine();
        }
        sb.AppendLine("Rules held by every layout (checked by the generator and by `check-layouts.py`): rooms entered from the south; arenas <= 140 studs (boss exempt); 24-stud trails; height only steps down on trails (stairs slope 0.17, ramps <= 0.2, lifts); no stacked or spiral levels; at least 40 studs of rock between areas at different heights; nothing tall on the camera side (south/east) - dress tall rock on north/west only.");
        return sb.ToString();
    }
}

