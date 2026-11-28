namespace Dungeons;

// Dungeon data. Sources: Game Design v2 sheet (Maps tab: list, themes, zone objectives, room tables for
// Ember/Barrows/Storm) and the Notion "Level Design v1" pages (room names in walking order).
public static class Catalog
{
    static R S(string n) => new(n, "start");
    static R A(string n, string mon, params string[] f) => new(n, "arena", mon, f);
    static R Ev(string n, string mon, params string[] f) => new(n, "event", mon, f);
    static R J(string n, params string[] f) => new(n, "junction", "", f);
    static R B(string n, string boss, params string[] f) => new(n, "boss", "", new[] { "boss:" + boss }.Concat(f).ToArray());
    static Side Opt(int p, string n, string mon = "", params string[] f) => new(p, n, "optional", mon, f);
    static Side Sec(int p, string n) => new(p, n, "secret");
    static string[] H(string s) => new[] { "hazard:" + s };

    // A standard zone: rooms[0] is the safe start; one trail between each pair of rooms.
    static ZoneDef Z(string title, string feel, string inter, double y0, R[] rooms, int[] lens, int[] drops, Side[] sides, Side[] alt = null, string trailHazard = null, Dictionary<int, string> gated = null, Dictionary<int, string> flags = null, Dictionary<int, string[]> tfeats = null)
    {
        var z = new ZoneDef { Title = title, Feel = feel, Interaction = inter, StartY = y0, Rooms = rooms.ToList(), Sides = sides.ToList(), AltSides = alt?.ToList() };
        for (int i = 0; i < rooms.Length - 1; i++)
        {
            var feats = new List<string>();
            if (trailHazard != null && i % 2 == 1) feats.Add("hazard:" + trailHazard);
            if (tfeats != null && tfeats.TryGetValue(i, out var tf)) feats.AddRange(tf);
            string fl = "";
            if (gated != null && gated.TryGetValue(i, out var g)) fl += "gated:" + g;
            if (flags != null && flags.TryGetValue(i, out var ff)) fl += (fl.Length > 0 ? "," : "") + ff;
            z.Trails.Add(new T(lens[i], drops[i], "", feats.ToArray(), fl));
        }
        return z;
    }

    public static List<DungeonDef> All() => new() { Grotto(), Barrows(), Storm(), Rimeback(), Duneglass(), Crystal(), Abyssal(), Eclipse() };

    // ---------------- 2 Sunken Grotto (concept doc + owner rules of 23 Nov; trails halved 28 Nov) ----------------
    static DungeonDef Grotto()
    {
        var d = new DungeonDef { Number = 2, Key = "02-sunken-grotto", Name = "Sunken Grotto", Theme = "Flooded sea caves", Boss = "Drowned Hydra", MiniBoss = "Coral Crusher", Hazards = "Shallow water slows, deep eel lanes, rising tide", Twist = "Tide: faster in water; Sporeling pops leave a slowing puddle", Bg = "#1b5767", BgLabel = "deep water around everything", Source = "docs/DUNGEON-SUNKEN-GROTTO-CONCEPT.md + owner rules 23 Nov (no spiral, no stacked levels)", RouteMin = 1650, RouteMax = 2100 };
        var z1 = new ZoneDef
        {
            Title = "Drained Caves (Sunlit Grotto)", Feel = "bright upper caves open to the sky, quays, small waterfalls", Interaction = "open 3 sluice valves; each drains the flooded trail ahead, the third drains the Sluice Chamber basin", StartY = 96,
            Rooms = new() { S("1-01 Harbour Steps"), A("1-02 Tidepool Cave", "Tide Mosslings + Tide Sporelings", "hazard:shallow puddles slow 15%"), J("Shell Fork"), A("1-03 Valve Gallery", "Tide Warriors + Eel Lurker lane", "interact:Sluice valve 1 (hold 3 s)", "hazard:eel lane (west wall)"), A("1-04 Kelp Grotto", "Tide Warriors + Tide Sporelings", "interact:Sluice valve 2"), new R("1-05 Sluice Chamber", "event", "2 waves while valve 3 is held", new[] { "interact:Sluice valve 3 (hold 10 s)", "drain" }, "Arena5", 12) },
            Trails = new() { new T(11, 12, "Trail A (Quay Stair)", new[] { "decor:siren pools (pair)", "hazard:eel hole" }), new T(8, 12, "Trail B1 (Sea Stair)", new[] { "decor:siren pools (pair)" }), new T(9, 0, "Trail B2"), new T(11, 0, "Trail C", new[] { "decor:siren pools (pair)" }, "flooded,gated:flooded until valve 1"), new T(8, 0, "Trail D", null, "flooded,gated:flooded until valve 2") },
            Sides = new() { Sec(2, "1-S1 Hermit's Nook"), Opt(1, "Shell Shrine (extra)", "Tide Mosslings guard a shell chest") },
            AltSides = new() { Sec(2, "1-S1 Hermit's Nook") },
        };
        var z2 = new ZoneDef
        {
            Title = "Pearl Shrine (Drowned Town)", Feel = "drowned harbour town, coral, pink and aqua glow", Interaction = "water machines: ride the water lift down, take the Tide Lens, defend the shrine through the Rising Tide (3 steps)", StartY = 72,
            Rooms = new() { S("2-01 Drained Hall"), A("2-02 Coral Plaza (in a pit)", "Tide Warriors + Reef Guard intro"), J("Cascade Rim", "decor:waterfall view"), A("2-03 Plunge Pool Landing", "Pearl Sirens on perch rocks + Tide Warriors", "decor:plunge pool", "decor:siren perch rocks"), A("2-04 Lens Vault", "ambush from the floor drains", "interact:Tide Lens (lift it to start)"), Ev("2-05 Pearl Shrine", "Rising Tide: 3 steps of Tide Warriors", "interact:Pearl Shrine (has HP)", "miniboss:Coral Crusher", "hazard:outer ring floods each step") },
            Trails = new() { new T(14, 24, "Grand Stair"), new T(10, 0, "Trail F", new[] { "decor:siren pools (pair)" }), new T(12, 12, "Cascade Stair", new[] { "decor:waterfall beside the stair", "decor:siren pools (pair)" }), new T(3, 12, "Water lift", null, "lift"), new T(10, 0, "Shrine Walk") },
            Sides = new() { Sec(2, "2-S1 Pearl Diver's Grave") },
            AltSides = new() { Sec(2, "2-S1 Pearl Diver's Grave") }, // extra Coral Garden dropped 28 Nov: with longer trails it always touched another room
        };
        var z3 = new ZoneDef
        {
            Title = "Shipwreck Halls (Siren Deep)", Feel = "air-filled hall under the sea, broken wreck, deep blue light", Interaction = "light siren lanterns (hold 2 s, calm circle blocks Siren Song) and free 3 trapped divers", StartY = 24,
            Rooms = new() { S("3-01 Hull Breach"), A("3-02 Cargo Hold", "Pearl Siren intro + Tide Warriors", "interact:2 siren lanterns", "decor:hull-hole pools"), A("3-03 Captain's Deck", "Reef Guard + Tide Oracle + Tide Warriors", "interact:Diver 1 (2 s)"), A("3-04 Flooded Gun Deck", "Eel Lurkers + Tide Warriors", "interact:Diver 2", "hazard:deep eel lanes"), new R("3-05 Siren Hall (Keel Gate)", "arena", "Siren Queen calls Tide Warriors every 15 s", new[] { "interact:Diver 3 + 3 siren lanterns", "elite:Siren Queen" }), B("B-01 Hydra Lair", "Drowned Hydra", "interact:4 tide valves") },
            Trails = new() { new T(8, 12, "Trail H (ship stairs)"), new T(8, 0, "Trail I", new[] { "interact:siren lantern" }), new T(10, 12, "Trail J (Chain Bridge)", null, "bridge"), new T(8, 0, "Trail K", new[] { "decor:siren pools (pair)", "interact:siren lantern" }), new T(8, 12, "Glass Way (air tunnel)", null, "glass") },
            Sides = new() { Opt(2, "3-T1 Captain's Strongbox", "elite guard", "elite:Strongbox guard"), Opt(1, "Diver's Stash (extra)", "Tide Warriors") },
            AltSides = new() { Opt(2, "3-T1 Captain's Strongbox", "elite guard", "elite:Strongbox guard") },
        };
        d.Zones.AddRange(new[] { z1, z2, z3 });
        d.Notes = "Picked from the revised 23 Nov set: zone 1 = candidate B's side rooms (Hermit's Nook + extra Shell Shrine), zone 2 = candidate A's (Pearl Diver's Grave only), zone 3 = candidate B's (Strongbox + extra Diver's Stash). Trails were halved on 28 Nov, then lengthened again the same day so each zone is as long as Mossgate / Ember Forge (owner: same or longer); every trail shape was re-rolled: these are new maps with the same rooms, not the old pictures shortened. Coral Plaza no longer has the aqueduct; the spiral is a stair beside the waterfall plus a short water lift.";
        return d;
    }

    // ---------------- 4 Bone Barrows (sheet room tables of 20 Nov + Notion v1 names for starts/secrets/treasure) ----------------
    static DungeonDef Barrows()
    {
        var d = new DungeonDef { Number = 4, Key = "04-bone-barrows", Name = "Bone Barrows", Theme = "Haunted burial mounds under a grey sky", Boss = "The Barrow King", MiniBoss = "Grave Knight", Hazards = "Curse zones (healing -50% inside) until each seal breaks; mist", Twist = "Grave: hits lower healing received by 10% for 3 s", Bg = "#3a3f47", BgLabel = "grey mist, burial mounds and rock between areas", Source = "Sheet Maps tab room tables (DEC-064) + Notion 'Bone Barrows: Level Design v1'", RouteMin = 1650, RouteMax = 2100 };
        d.Zones.Add(Z("Barrow Fields", "grey mist over burial mounds, crooked grave lanterns", "light the 4 grave lanterns (stand 3 s; lit circle stops curse zones and Rattlebone reassembly)", 72,
            new[] { S("1-01 Barrow Gate"), A("1-02 Mist Gate", "GH:4 | GH:3 GRB:1", "hazard:mist: enemies seen within 40 studs"), A("1-03 Lantern Row", "GRB:2 GH:2 | GLS:2", "interact:Grave lantern 1", "interact:Grave lantern 2"), A("1-04 Sunken Mounds", "GBR:2 GH:3 | CW:1 GRB:1", "hazard:curse zone"), A("1-05 Lantern Hill", "GSG:1 GRB:2 | GLS:1 GBC:1 GH:2", "interact:Grave lantern 3", "interact:Grave lantern 4") },
            new[] { 12, 12, 12, 12 }, new[] { 12, 0, 12, 0 },
            new[] { Opt(2, "1-T1 Gravedigger's Shed", "guarded chest"), Sec(3, "1-S1 Hollow Stump Cellar") },
            new[] { Sec(2, "1-S1 Hollow Stump Cellar") }, trailHazard: "curse pool beside the trail"));
        d.Zones.Add(Z("Ossuary", "halls of stacked bones, bone piles, curse pools", "smash the bone heaps (each raises a Rattlebone every 10 s until smashed)", 48,
            new[] { S("2-01 Ossuary Landing"), A("2-02 Bone Gallery", "GBC:1 GRB:2 | GH:3 GLS:1"), A("2-03b Skull Gallery", "Ghouls + Grave Lantern Shades (placeholder)"), Ev("2-04 Ossuary", "GH:5 | GRB:3 GLS:1 | CW:1 GBC:1 GH:3 | GKN:1 GRB:2", "interact:6 bone heaps (3 hits each)", "miniboss:Grave Knight") },
            new[] { 18, 18, 18 }, new[] { 12, 0, 12 },
            new[] { Opt(1, "2-03 Charnel Vault", "CW:1 GSG:1 | GBR:2 GH:2") },
            new[] { Opt(1, "2-03 Charnel Vault", "CW:1 GSG:1 | GBR:2 GH:2"), Opt(2, "2-T1 Skull Vault", "light 3 skull lamps in 10 s") }));
        d.Zones.Add(Z("Royal Tombs", "long royal tombs, banners, sarcophagi, purple seal runes", "break the 3 cursed seals (crystal with HP; immune while a Bonebinder lives)", 24,
            new[] { S("3-01 Royal Stair"), A("3-02 Tomb Stair", "GSG:1 GRB:2 | GLS:2 GH:2", "hazard:curse zone"), A("3-03 Seal of Bones", "GBC:1 GH:3 | CW:1 GBR:1", "interact:Cursed seal 1"), A("3-04 Seal of Ash", "GRB:3 GSG:1 | GLS:1 CW:1 GH:2", "interact:Cursed seal 2"), A("3-05 Royal Gate", "GH:4 GRB:2 | GBC:1 GSG:1 GLS:1", "interact:Cursed seal 3"), B("B-01 Throne Hall", "The Barrow King", "interact:4 spirit lanterns") },
            new[] { 9, 8, 9, 8, 9 }, new[] { 12, 0, 12, 0, 12 },
            new[] { Opt(2, "3-T1 Royal Treasury", "elite guard", "elite:Barrow Shieldbearer"), Sec(3, "3-S1 Queen's Burial Niche") },
            new[] { Sec(2, "3-S1 Queen's Burial Niche") }));
        d.Notes = "Room names and waves are the sheet's (newer than Notion). '2-03b Skull Gallery' comes from the Notion v1 page so zone 2 has three fights before the event; the sheet has no wave table for it.";
        return d;
    }

    // ---------------- 5 Stormspire ----------------
    static DungeonDef Storm()
    {
        var d = new DungeonDef { Number = 5, Key = "05-stormspire", Name = "Stormspire", Theme = "Lightning-struck sky tower", Boss = "Storm Roc", MiniBoss = "Gale Matron", Hazards = "Lightning strike circles, wind gusts push 6 studs (railings, no fall death)", Twist = "Storm: hits arc a small shock to the nearest other player", Bg = "#3b4a63", BgLabel = "open sky and cloud below (railings everywhere)", Source = "Sheet Maps tab room tables (DEC-064) + Notion 'Stormspire: Level Design v1'" };
        d.Zones.Add(Z("Lower Spire", "cracked brass dynamos, storm coils, tower base", "charge the 3 storm coils (stand within 6 studs for 6 s) to start the lift", 72,
            new[] { S("1-01 Foyer Landing"), A("1-02 Spire Foot", "SML:3 HP:2 | SSS:2", "hazard:lightning circles every 10 s"), A("1-03 Coil Hall", "SSG:1 SML:2 | SMM:1 SLS:1", "interact:Storm coil 1"), A("1-04 Cable Stair", "HP:4 | SW:1 SML:2", "hazard:harpy dives"), A("1-05 Twin Coils", "SSG:1 SSS:2 | HP:3 SW:1 | SMM:1 SML:2", "interact:Storm coil 2", "interact:Storm coil 3 + lift") },
            new[] { 6, 6, 6, 6 }, new[] { 12, 0, 12, 0 },
            new[] { Opt(2, "1-T1 Lightning Cache", "guarded chest"), Sec(3, "1-S1 Rooftop Nook") },
            new[] { Sec(3, "1-S1 Rooftop Nook") }, trailHazard: "lightning circle"));
        d.Zones.Add(Z("Wind Bridges", "open wind bridges with rails, sky, harpy roosts", "cross the spans while gusts push (crank the windvane to lower the last span)", 48,
            new[] { S("2-01 Gate Landing"), A("2-02 First Bridge", "HP:4 SSS:1 | SLS:2", "hazard:gust every 10 s"), A("2-03 Anchor Platform (Notion v1)", "Harpies + Skyhook Warden (placeholder)", "interact:Windvane crank (hold 6 s)"), Ev("2-04 Matron's Perch", "HP:4 | SW:1 SSS:2 | SSG:1 SMM:1 HP:3 | GM:1", "miniboss:Gale Matron", "hazard:gusts on the perch") },
            new[] { 8, 8, 8 }, new[] { 12, 0, 12 },
            new[] { Opt(1, "2-03 Rookery", "SFO:1 SML:2 | HP:3", "elite:Storm Overseer"), Sec(2, "2-S1 Windmill Loft") },
            new[] { Opt(1, "2-03 Rookery", "SFO:1 SML:2 | HP:3", "elite:Storm Overseer") },
            trailHazard: "wind gust lane", flags: new() { [0] = "bridge", [1] = "bridge", [2] = "bridge" }));
        d.Zones.Add(Z("Spire Crown", "crown of lightning rods, wind lanes", "ground the 4 lightning rods (stand on the rod plate 4 s)", 24,
            new[] { S("3-01 Crown Stair"), A("3-02 Crown Gallery", "SSG:1 SLS:2 | SML:3", "hazard:ungrounded rods strike every 12 s"), A("3-03 West Rod Terrace", "SW:1 HP:3 | SMM:1 SSS:2", "interact:Lightning rod 1", "interact:Lightning rod 2"), A("3-04 East Rod Terrace", "SFO:1 SLS:1 | SSG:1 SML:2 HP:2", "interact:Lightning rod 3", "interact:Lightning rod 4", "elite:Storm Overseer"), A("3-05 Sky Gate", "SML:3 SW:1 | SSS:2 SMM:1 | HP:4 SLS:1"), B("B-01 Eye of the Storm", "Storm Roc", "interact:4 lightning rods at the edges") },
            new[] { 4, 3, 4, 3, 4 }, new[] { 12, 0, 12, 0, 12 },
            new[] { Opt(2, "3-T1 Thunder Vault", "elite guard", "elite:Thunder Elemental"), Sec(3, "3-S1 Lightning Archive") },
            new[] { Sec(2, "3-S1 Lightning Archive") }));
        d.Notes = "HEIGHT CONFLICT: a sky tower naturally climbs UP (the lift rises), but the standing rule is one-way step-DOWNS, so these layouts descend. If the owner wants the tower to climb, the same layouts can be flipped to one-way step-ups (still no stacking). Zone 2 bridges are straight decks across open air (no room under them).";
        return d;
    }

    // ---------------- 6-10: Notion v1 rooms (old page names), sheet themes/bosses; monster lists are placeholders ----------------
    static DungeonDef Std(int num, string key, string name, string theme, string boss, string mini, string haz, string twist, string bg, string bgl, string src, ZoneDef[] zones, string notes)
    {
        var d = new DungeonDef { Number = num, Key = key, Name = name, Theme = theme, Boss = boss, MiniBoss = mini, Hazards = haz, Twist = twist, Bg = bg, BgLabel = bgl, Source = src, Notes = notes, PlaceholderNames = true };
        d.Zones.AddRange(zones); return d;
    }

    static ZoneDef Z1(string title, string feel, string inter, string[] n, string[] mon, string[][] f, string sideOpt, string sideSec, string hazard, Dictionary<int, string> gated = null)
        => Z(title, feel, inter, 72, new[] { S(n[0]), A(n[1], mon[0], f[0]), A(n[2], mon[1], f[1]), A(n[3], mon[2], f[2]), A(n[4], mon[3], f[3]) }, new[] { 6, 6, 6, 6 }, new[] { 12, 0, 12, 0 },
            sideSec != null ? new[] { Opt(2, sideOpt, "guarded chest"), Sec(3, sideSec) } : new[] { Opt(2, sideOpt, "guarded chest") },
            sideSec != null ? new[] { Sec(2, sideSec) } : new[] { Opt(1, sideOpt, "guarded chest") }, trailHazard: hazard, gated: gated);
    static ZoneDef Z2(string title, string feel, string inter, string[] n, string[] mon, string[][] f, string mini, Side[] sides, Side[] alt, string hazard)
        => Z(title, feel, inter, 48, new[] { S(n[0]), A(n[1], mon[0], f[0]), A(n[2], mon[1], f[1]), Ev(n[3], mon[2], f[2].Concat(new[] { "miniboss:" + mini }).ToArray()) }, new[] { 8, 8, 8 }, new[] { 12, 0, 12 }, sides, alt, trailHazard: hazard);
    static ZoneDef Z3(string title, string feel, string inter, string[] n, string[] mon, string[][] f, string bossRoom, string boss, string[] bossF, string opt, string elite, string sec, string hazard)
        => Z(title, feel, inter, 24, new[] { S(n[0]), A(n[1], mon[0], f[0]), A(n[2], mon[1], f[1]), A(n[3], mon[2], f[2]), A(n[4], mon[3], f[3]), B(bossRoom, boss, bossF) }, new[] { 4, 3, 4, 3, 4 }, new[] { 12, 0, 12, 0, 12 },
            new[] { Opt(2, opt, "elite guard", "elite:" + elite), Sec(3, sec) }, new[] { Sec(2, sec) }, trailHazard: hazard);
    static string[] I(string s) => new[] { "interact:" + s };
    static string[] HZ(string s) => new[] { "hazard:" + s };
    static readonly string[] None = Array.Empty<string>();

    static DungeonDef Rimeback() => Std(6, "06-rimeback-peaks", "Rimeback Peaks", "Frozen mountain pass in a blizzard", "Rimecoil Wyrm", "Wendigo Stalker", "Freezing fog slows; chill stacks freeze at 3; avalanche snow rings", "Frost: hits add chill; 3 chill freezes you for 1 s", "#4a5f73", "snow cliffs and drifts between areas", "Sheet Maps tab (themes, bosses) + Notion 'Frostveil Peaks: Level Design v1' (old name)", new[] {
        Z1("Avalanche Trail", "snow trails under avalanche cliffs, freezing fog", "thaw 3 frozen gates at braziers (3 s channel; last one a 10 s hold)",
            new[] { "1-01 Trailhead", "1-02 Switchback", "1-03 Gate Shelf", "1-04 Rockfall Ledge", "1-05 Frozen Gate" },
            new[] { "Frost Mosslings + Ice Wolves", "Frost SlateGuard + Frost Sporelings", "Ice Wolves + Ridge Ram", "Frost MossMender + Ridge Rams + Frost Burrowroots" },
            new[] { None, I("Brazier 1 (thaws gate 1)"), I("Brazier 2").Concat(HZ("falling snow rings")).ToArray(), I("Brazier 3 (10 s hold)") }, "1-T1 Hunter's Cache", "1-S1 Snowdrift Hollow", "freezing fog",
            new() { [2] = "frozen gate 1 (thaws at brazier 1)", [3] = "frozen gate 2 (thaws at brazier 2)" }),
        Z2("Moonlit Camp", "moonlit camp in a blizzard, tents, firewood", "carry 3 fuel bundles to the camp fire, then defend the fire (it has HP)",
            new[] { "2-01 Camp Gate", "2-02 Tent Row", "2-03 Firewood Store", "2-04 Moonlit Camp" },
            new[] { "Ice Wolves + Frost Mosslings", "Ridge Rams + Frost Sporelings", "Blizzard waves: Ice Wolves, Frost SlateGuard" },
            new[] { None, I("3 fuel bundles"), I("Camp fire (has HP)").Concat(HZ("shrinking blizzard")).ToArray() }, "Wendigo Stalker",
            new[] { Sec(1, "2-S1 Trapper's Tent"), Opt(2, "2-T1 Frozen Larder", "crack 3 ice crates in 8 s") }, new[] { Opt(2, "2-T1 Frozen Larder", "crack 3 ice crates in 8 s") }, "snow drift"),
        Z3("Ice Caverns", "glittering ice caves, trapped spirits, cold blue light", "free 3 trapped ice spirits (3 s channel each)",
            new[] { "3-01 Cave Mouth", "3-02 Icefall Passage", "3-03 Spirit Cell A", "3-04 Spirit Cell B", "3-05 Wyrm Gate" },
            new[] { "Frost SlateGuard + Ice Wolves", "Frost Burrowroots + Frost MossMender", "Ridge Rams + Frost Mosslings", "Ice Wolves + Ridge Ram + Frost SlateGuard" },
            new[] { None, I("Ice spirit 1"), I("Ice spirit 2").Concat(HZ("thick fog")).ToArray(), I("Ice spirit 3") }, "B-01 Wyrm Hollow", "Rimecoil Wyrm", new[] { "interact:4 ember pylons (warm circles)" }, "3-T1 Frozen Hoard", "Yeti Brute", "3-S1 Crystal Grotto", "icicle drop") },
        "Room names come from the 17 Nov Notion page (written under the old name Frostveil Peaks). Monster lists are placeholders built from the sheet's roster (Frost variants, Ice Wolf, Ridge Ram): the sheet has no room tables for dungeons 6-10 yet.");

    static DungeonDef Duneglass() => Std(7, "07-duneglass-ruins", "Duneglass Ruins", "Desert sun ruins of glass and sandstone", "The Gilded Sphinx", "Sand Colossus", "Sun beam lanes burn; hot sand -10% speed; wrong rune tile burns", "Dune: 10% Evasion until first hit (sand veil)", "#8a6a3a", "dunes and sandstone cliffs between areas", "Sheet Maps tab + Notion 'Sunscorch Ruins: Level Design v1' (old name)", new[] {
        Z1("Sand Courts", "buried desert city, sun-baked courts, bronze mirrors", "turn the 4 sun mirrors (3 s; mirrors 3 and 4 within 15 s of each other)",
            new[] { "1-01 Gate Steps", "1-02 Dust Court", "1-03 Mirror Court A", "1-04 Serpent Colonnade", "1-05 Sundial Court" },
            new[] { "Dune Mosslings + Scarab Swarm", "Dune SlateGuard + Dune SlateSlingers", "Tomb Mummies + Dune Burrowroots", "Scarab Swarms + Dune Rattlebones + Tomb Mummy" },
            new[] { None, I("Sun mirror 1"), I("Sun mirror 2"), I("Sun mirrors 3 + 4") }, "1-T1 Merchant's Stash", "1-S1 Hidden Cistern", "sun beam lane"),
        Z2("Hall of Riddles", "gilded halls, rune floor tiles, mummies", "rune floor puzzle: stand on the tile that matches the symbol (3 rounds, 10 s each)",
            new[] { "2-01 Riddle Gate", "2-02 Mummy Gallery", "2-03 Rune Antechamber", "2-04 Hall of Riddles" },
            new[] { "Tomb Mummies + Dune Rattlebones", "Dune SlateGuard + Scarab Swarm", "Rune rounds: Tomb Mummies, Scarab Swarms" },
            new[] { None, I("Rune wall (lesson)"), I("Rune floor (3 rounds)").Concat(HZ("wrong tile burns")).ToArray() }, "Sand Colossus",
            new[] { Opt(2, "2-T1 Gilded Treasury", "elite guard", "elite:Bronze Sentinel") }, new[] { Opt(1, "2-T1 Gilded Treasury", "elite guard", "elite:Bronze Sentinel") }, "hot sand"),
        Z3("Inner Vault", "vault chambers, scarab idols, pulsing beam lanes", "break the 3 scarab idols",
            new[] { "3-01 Vault Entry", "3-02 Scarab Hall", "3-03 Idol Chamber I", "3-04 Idol Chamber II", "3-05 Idol Chamber III" },
            new[] { "Scarab Swarms + Dune Mosslings", "Tomb Mummies + Dune SlateGuard", "Dune Burrowroots + Scarab Swarm", "Tomb Mummies + Dune Rattlebones + Dune SlateSlingers" },
            new[] { None, I("Scarab idol 1"), I("Scarab idol 2"), I("Scarab idol 3") }, "B-01 Sphinx Terrace", "The Gilded Sphinx", new[] { "interact:8 rune plates + 4 sun mirrors" }, "3-T1 Royal Strongbox", "Bronze Sentinel", "3-S1 Beetle Burrow", "sun beam lane") },
        "Room names come from the 17 Nov Notion page (old name Sunscorch Ruins). Monster lists are placeholders from the sheet roster (Dune variants, Scarab Swarm, Tomb Mummy).");

    static DungeonDef Crystal() => Std(8, "08-crystal-depths", "Crystal Depths", "Glowing crystal mine", "The Prism Eye", "Gazer", "Reflected beams (dotted path shown first); mine carts push 4 studs", "Crystal: reflect 20% of ranged damage taken from the front", "#2f2a4a", "dark mine rock and crystal seams between areas", "Sheet Maps tab + Notion 'Crystal Depths: Level Design v1'", new[] {
        Z1("Mine Shafts", "glowing crystal mine, ore carts, rails, lamp-lit shafts", "restart 3 crystal carts with levers (3 s; cart 3 is a 10 s hold); moving carts push",
            new[] { "1-01 Pit Entrance", "1-02 Loading Dock", "1-03 Cart Shed", "1-04 Winch Tunnel", "1-05 Switchyard" },
            new[] { "Crystal Mosslings + Shard Bats", "Crystal SlateGuard + Crystal Sporelings", "Shard Bats + Crystal Burrowroots", "waves from both rail tunnels: Crystal SlateSlingers, Mirror Warden" },
            new[] { None, I("Cart lever 1"), I("Cart lever 2"), I("Cart lever 3 (10 s hold)") }, "1-T1 Foreman's Locker", "1-S1 Collapsed Seam", "cart rail (push)"),
        Z2("Mirror Hall", "mirror-polished halls, beams bouncing off crystal faces", "rotate 3 floor mirrors (3 s) to send the wall beam onto 3 door crystals",
            new[] { "2-01 Hall Landing", "2-02 Facet Gallery", "2-03 Beam Antechamber", "2-04 Mirror Hall" },
            new[] { "Mirror Wardens + Crystal Mosslings", "Shard Bats + Crystal SlateGuard", "beam waves: Mirror Wardens, Shard Bats" },
            new[] { None, I("Fixed mirror (lesson)"), I("3 floor mirrors + 3 door crystals").Concat(HZ("reflected beams")).ToArray() }, "Gazer",
            new[] { Opt(2, "2-T1 Lens Cabinet", "elite guard", "elite:Crystal Golem") }, new[] { Opt(1, "2-T1 Lens Cabinet", "elite guard", "elite:Crystal Golem") }, "reflected beam"),
        Z3("Heart Vein", "corrupted crystal vein, geodes, darker corrupt zones", "shatter the 3 corrupted crystals",
            new[] { "3-01 Vein Entry", "3-02 Geode Cavern", "3-03 Corrupted Crystal I", "3-04 Corrupted Crystal II", "3-05 Corrupted Crystal III" },
            new[] { "Crystal Burrowroots + Shard Bats", "Mirror Warden + Crystal Sporelings", "Crystal SlateGuard + Shard Bats", "Mirror Wardens + Crystal SlateSlingers + Crystal Mosslings" },
            new[] { None, I("Corrupted crystal 1"), I("Corrupted crystal 2"), I("Corrupted crystal 3") }, "B-01 Prism Chamber", "The Prism Eye", new[] { "interact:6 crystal pillars + 4 focus pylons" }, "3-T1 Vein Strongbox", "Geode Lurker", "3-S1 Glowing Pocket", "corrupt zone") },
        "Room names come from the 17 Nov Notion page. Monster lists are placeholders from the sheet roster (Crystal variants, Shard Bat, Mirror Warden).");

    static DungeonDef Abyssal() => Std(9, "09-abyssal-rift", "Abyssal Rift", "Torn space between worlds", "The Hollow Maw", "Rift Warden", "Gravity pulls (capped at 8 studs); soft rift edges; void mist -25% healing", "Void: hits pull you 2 studs toward the monster", "#241a33", "the void between floating chunks", "Sheet Maps tab + Notion 'Abyssal Rift: Level Design v1'", new[] {
        Z1("Broken Shore", "floating shore chunks, driftwood, purple rift tears", "close 3 small rifts (3 s; the last is a 10 s hold)",
            new[] { "1-01 Cracked Landing", "1-02 Splinter Beach", "1-03 First Rift Cove", "1-04 Shard Flats", "1-05 Third Rift Basin" },
            new[] { "Void Mosslings + Void Spawn", "Void Lantern Shades + Void Sporelings", "Anchor Leeches + Void Spawn", "Void MossMender + Void Bonebinder + Void Spawn" },
            new[] { None, I("Rift 1"), I("Rift 2"), I("Rift 3 (10 s hold)") }, "1-T1 Wreck Cache", null, "gravity pull"),
        Z2("Gravity Wells", "upside-down gardens, anchor stones with chains, gravity rings", "hold 3 anchor stones (stand in the ring 25 s each; stones have HP)",
            new[] { "2-01 Anchor Landing", "2-02 Pull Terrace", "2-03 Horror Pit", "2-04 Anchor Wells" },
            new[] { "Void Spawn + Anchor Leeches", "Void Lantern Shades + Void Bonebinder", "anchor waves: Anchor Leeches, Void Spawn" },
            new[] { HZ("gravity rings"), None, I("3 anchor stones (25 s each)") }, "Rift Warden",
            new[] { Sec(1, "2-S1 Inverted Garden"), Opt(2, "2-T1 Floating Cache", "hit 3 gravity plates in 8 s") }, new[] { Opt(2, "2-T1 Floating Cache", "hit 3 gravity plates in 8 s") }, "soft rift edge"),
        Z3("The Deep Gate", "rift colonnade, void mist, tentacle portals", "seal 3 tentacle portals (4 s channel each)",
            new[] { "3-01 Gate Approach", "3-02 Seer Colonnade", "3-03 Portal Hall A", "3-04 Portal Hall B", "3-05 Deep Gate Portal" },
            new[] { "Void Bonebinder + Void Mosslings", "Void Spawn + Anchor Leeches", "Void MossMender + Void Lantern Shades", "Void Spawn + Void Bonebinder + Anchor Leeches" },
            new[] { HZ("void mist"), I("Tentacle portal 1"), I("Tentacle portal 2"), I("Tentacle portal 3") }, "B-01 The Deep Maw", "The Hollow Maw", new[] { "interact:4 anchor stones + 6 rift pillars" }, "3-T1 Warden's Cache", "Tentacle Horror", "3-S1 Maw Window", "void mist") },
        "Room names come from the 17 Nov Notion page (its boss is 'The Deep One'; the sheet's newer name The Hollow Maw is used). Zone 1 has no secret room on that page. The Inverted Garden ('walk up the wall pad') is drawn as a normal side room on its own floor: no upside-down or stacked floors. Monster lists are placeholders.");

    static DungeonDef Eclipse() => Std(10, "10-eclipse-citadel", "Eclipse Citadel", "Shattered castle in the sky; day and night swap every 30 s", "The Eclipse Tyrant", "Starfallen General", "Day and night switch every 30 s; soft broken edges; day-only sun-glare fire lanes", "Eclipse: +15% damage in their phase (day or night), -15% in the other", "#2a2440", "open sky between the floating castle pieces", "Sheet Maps tab + Notion 'Throne of the Fallen Star: Level Design v1' (old name)", new[] {
        Z1("Star Ramparts", "shattered sky castle, broken towers, dark beacon fires", "relight the 4 beacons (3 s; beacon 4 is a 10 s hold)",
            new[] { "1-01 Broken Drawbridge", "1-02 Gatehouse Yard", "1-03 Beacon Walk A", "1-04 Beacon Walk B", "1-05 Twin Beacon Tower" },
            new[] { "Star Knights + Eclipse Rattlebones", "Eclipse SlateSlingers + Eclipse Lantern Shades", "Eclipse Hounds + Eclipse SlateGuard", "waves: Star Knights, Eclipse Hounds, Eclipse MossMender" },
            new[] { None, I("Beacon 1"), I("Beacon 2"), I("Beacons 3 + 4 (10 s hold)") }, "1-T1 Armoury Vault", null, "soft broken edge"),
        Z2("Eclipse Court", "court under an endless eclipse, pillars, hanging chains", "survive the 90 s day/night event (4 lantern posts flash before each switch)",
            new[] { "2-01 Court Gate", "2-02 Dusk Arcade", "2-03 Chainbinder Hall", "2-04 Eclipse Court" },
            new[] { "Eclipse Hounds + Eclipse Bonebinder", "Star Knights + Eclipse Lantern Shades", "day/night waves: Star Knights by day, Eclipse Hounds by night" },
            new[] { None, None, I("4 lantern posts").Concat(HZ("day/night switch")).ToArray() }, "Starfallen General",
            new[] { Sec(1, "2-S1 Hidden Observatory"), Opt(2, "2-T1 Mirror Gallery", "hit 4 floating prisms in one night") }, new[] { Opt(2, "2-T1 Mirror Gallery", "hit 4 floating prisms in one night") }, "day fire lane"),
        Z3("Throne Stair", "broken stair landings, floating rock, day fire lanes", "break the 3 eclipse chains (4 s channel each)",
            new[] { "3-01 Stair Foot", "3-02 Shattered Landing", "3-03 Chain Landing 1", "3-04 Chain Landing 2", "3-05 Throne Stair Summit" },
            new[] { "Eclipse SlateGuard + Eclipse Rattlebones", "Star Knights + Eclipse Hounds", "Eclipse Bonebinder + Eclipse SlateSlingers", "Star Knights + Eclipse Hounds + Eclipse MossMender" },
            new[] { HZ("broken edges"), I("Eclipse chain 1"), I("Eclipse chain 2").Concat(HZ("day fire lanes")).ToArray(), I("Eclipse chain 3") }, "B-01 Throne Hall", "The Eclipse Tyrant", new[] { "interact:4 star prisms + 6 pillars" }, "3-T1 Crown Vault", "Gloam Bulwark", "3-S1 Broken Spire Ledge", "day fire lane") },
        "HEIGHT CONFLICT: 'the final climb to the throne' and the Throne Stair zone would climb UP, but the standing rule is one-way step-DOWNS, so these layouts descend (flip to step-ups if the owner prefers; still no stacking). Room names come from the 17 Nov Notion page (old name Throne of the Fallen Star). Zone 1 has no secret room on that page. Monster lists are placeholders.");
}
