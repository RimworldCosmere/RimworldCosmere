using System.Collections.Generic;
using Cosmere.Core.Comp.Game;
using Cosmere.Core.Def;
using InterstellarFramework.Planets;
using InterstellarFramework.SystemView;
using InterstellarFramework.SystemView.Data;
using RimWorld;
using RimWorld.Planet;
using Verse;
using SystemBodyDef = InterstellarFramework.SystemView.BodyDef;

namespace Cosmere.Core.Util;

/// <summary>
///     Reading and setting the world a save is on.
/// </summary>
/// <remarks>
///     Deliberately has no cached variant. The shard equivalent used to cache and never
///     invalidate, so three MapComponents latched a stale answer and one of them disagreed with
///     itself. Reading the component is cheap; do not add a cache back.
/// </remarks>
public static class WorldUtility {
    public static CosmereWorld? Component => Verse.Current.Game?.GetComponent<CosmereWorld>();

    /// <summary>Gets the save's world, or null before one has been chosen.</summary>
    public static CosmereWorldDef? Primary => Component?.primary;

    private static readonly HashSet<int> MapsReportedWithoutPlanetDef = [];

    /// <summary>The world a map is on. Null when its planet belongs to no world.</summary>
    /// <returns>The world whose planet holds the map, or null for a null map or a planet no world points at.</returns>
    public static CosmereWorldDef? For(Map? map) {
        if (map == null) return null;

        Planet? planet = PlanetContext.For(map);
        if (planet != null && planet.def == null && map.IsPlayerHome && MapsReportedWithoutPlanetDef.Add(map.uniqueID)) {
            Log.Error($"WorldUtility: the colony map {map} is on a planet with no def. The start was never seeded with a star system.");
        }

        return planet != null ? For(planet) : For(map.Tile);
    }

    /// <summary>
    ///     The world a pawn is on: the map holding them, else the tile of their caravan. A pawn on
    ///     neither, such as a world pawn or one in transit, has no world.
    /// </summary>
    /// <returns>The world the pawn is on, or null when the pawn is on no map and in no caravan.</returns>
    public static CosmereWorldDef? For(Pawn? pawn) {
        if (pawn == null) return null;
        if (pawn.MapHeld != null) return For(pawn.MapHeld);

        Caravan? caravan = pawn.GetCaravan();
        return caravan != null ? For(caravan.Tile) : null;
    }

    /// <summary>
    ///     The world a tile is on. While the home planet generates, nothing is installed yet, so
    ///     the start planet of the draft answers instead.
    /// </summary>
    /// <returns>The world of the tile's planet, or null when the tile is on no planet or the planet belongs to no world.</returns>
    public static CosmereWorldDef? For(PlanetTile tile) {
        Planet? planet = PlanetContext.For(tile);
        if (planet != null) return For(planet);
        if (PlanetContext.Home != null) return null;

        SystemDraft? draft = SystemDraftComponent.Active;
        if (draft == null || draft.StartIndex < 0 || draft.StartIndex >= draft.Entries.Count) return null;

        return ForPlanetDef(SystemBodyDef.Named<PlanetDef>(draft.Entries[draft.StartIndex].defName));
    }

    /// <summary>The world a planet is. Null for a planet with no def, or one no world points at.</summary>
    /// <returns>The world whose <see cref="CosmereWorldDef.planet" /> is the planet's def, or null.</returns>
    public static CosmereWorldDef? For(Planet? planet) {
        return ForPlanetDef(planet?.def);
    }

    private static CosmereWorldDef? ForPlanetDef(PlanetDef? def) {
        if (def == null) return null;

        List<CosmereWorldDef> worlds = DefDatabase<CosmereWorldDef>.AllDefsListForReading;
        for (int i = 0; i < worlds.Count; i++) {
            if (worlds[i].planet == def) return worlds[i];
        }

        return null;
    }

    /// <summary>Gets every world whose mod is loaded, in author-declared order.</summary>
    public static List<CosmereWorldDef> All {
        get {
            List<CosmereWorldDef> worlds = [..DefDatabase<CosmereWorldDef>.AllDefsListForReading];
            worlds.SortBy(w => w.listOrder, w => w.defName);
            return worlds;
        }
    }

    public static void Set(CosmereWorldDef? world) {
        CosmereWorld? comp = Component;
        if (comp == null) {
            Log.Warn("WorldUtility: no CosmereWorld component, cannot set the world.");
            return;
        }

        comp.primary = world;
        Log.Info(
            $"World set to {world?.defName ?? "none"} " +
            $"(scenario '{Verse.Current.Game?.Scenario?.name ?? "none"}')."
        );
    }

    /// <summary>Whether <paramref name="world" /> is the one this save runs on.</summary>
    /// <returns>True when that world is the save's primary world. False when it is null.</returns>
    public static bool IsPrimary(CosmereWorldDef? world) {
        return world != null && Primary == world;
    }

    /// <summary>
    ///     Whether content belonging to <paramref name="world" /> should be running. True on a
    ///     cross-world save for every loaded world, which is what lets those scenarios reach
    ///     every system.
    /// </summary>
    /// <returns>True when that world's content should run: no world has been chosen yet, it is the chosen one, or the save is cross-world. False when the world is null.</returns>
    public static bool IsActive(CosmereWorldDef? world) {
        if (world == null) return false;

        CosmereWorldDef? current = Primary;
        if (current == null) return true;

        return current == world || current.crossWorld;
    }

    /// <summary>Whether content of <paramref name="world" /> runs on this map.</summary>
    /// <returns>True when the map is on that world or on the cross-world planet. False when either world is null.</returns>
    public static bool IsActive(CosmereWorldDef? world, Map? map) {
        return IsActiveOn(world, For(map));
    }

    /// <summary>Whether content of <paramref name="world" /> runs where this pawn is.</summary>
    /// <returns>True when the pawn is on that world or on the cross-world planet. False when either world is null.</returns>
    public static bool IsActive(CosmereWorldDef? world, Pawn? pawn) {
        return IsActiveOn(world, For(pawn));
    }

    /// <summary>Whether content of <paramref name="world" /> runs on this tile.</summary>
    /// <returns>True when the tile is on that world or on the cross-world planet. False when either world is null.</returns>
    public static bool IsActive(CosmereWorldDef? world, PlanetTile tile) {
        return IsActiveOn(world, For(tile));
    }

    /// <summary>
    ///     Whether a phenomenon should occur: you must be on its world, and at least one Shard
    ///     it belongs to must exist.
    /// </summary>
    /// <remarks>
    ///     Both halves matter and they answer different questions. Highstorms do not happen on
    ///     Scadrial because they are Roshar's; they do not happen at all without Honor, because
    ///     they are Honor's. Mists are Preservation's, on Scadrial. Gating on only one of the two
    ///     gets a save where Honor is switched off but the storms still roll in.
    /// </remarks>
    /// <returns>True when the world's content should run and at least one of those Shards exists in the save.</returns>
    public static bool IsActive(CosmereWorldDef? world, params ShardDef[] anyOf) {
        return IsActive(world) && ShardUtility.AreAnyEnabled(anyOf);
    }

    private static bool IsActiveOn(CosmereWorldDef? world, CosmereWorldDef? here) {
        return world != null && here != null && (here == world || here.crossWorld);
    }

    /// <summary>The world a xenotype is born to, for the ancestry floor. Null when it is nobody's.</summary>
    /// <returns>The first loaded shardworld that lists the xenotype, or null when the xenotype is null or no world claims it.</returns>
    public static CosmereWorldDef? WorldForXenotype(XenotypeDef? xenotype) {
        if (xenotype == null) return null;

        List<CosmereWorldDef> worlds = DefDatabase<CosmereWorldDef>.AllDefsListForReading;
        for (int i = 0; i < worlds.Count; i++) {
            if (worlds[i].crossWorld) continue;
            if (worlds[i].xenotypes.Contains(xenotype)) return worlds[i];
        }

        return null;
    }

    /// <summary>
    ///     The world a faction belongs to. Null for vanilla and DLC factions, which belong to no
    ///     shardworld.
    /// </summary>
    /// <returns>The shardworld named in the faction's defName, or null for a faction that names none.</returns>
    public static CosmereWorldDef? WorldForFaction(FactionDef? faction) {
        return WorldForDefName(faction?.defName);
    }

    /// <summary>
    ///     The world a def belongs to, read out of its own defName. Null when it names none.
    /// </summary>
    /// <remarks>
    ///     Everything we ship is named Cosmere_&lt;World&gt;_&lt;Kind&gt;_*, and the world's own
    ///     defName is that middle token, so this needs no per-def bookkeeping and a new shardworld
    ///     costs no code. A hand-kept list would fail silently: miss one entry and that def
    ///     disappears from its own world with nothing logged. The convention is covered by tests
    ///     instead.
    ///     <para>
    ///         Naming a def without a world token is meaningful rather than a mistake - it says
    ///         the def belongs to every world.
    ///     </para>
    /// </remarks>
    /// <returns>The shardworld whose defName appears in that defName, or null when the name is empty or carries no world token.</returns>
    public static CosmereWorldDef? WorldForDefName(string? defName) {
        if (string.IsNullOrEmpty(defName)) return null;

        List<CosmereWorldDef> worlds = DefDatabase<CosmereWorldDef>.AllDefsListForReading;
        for (int i = 0; i < worlds.Count; i++) {
            if (worlds[i].crossWorld) continue;
            if (defName.Contains(worlds[i].defName)) return worlds[i];
        }

        return null;
    }

    /// <summary>
    ///     The Shards a pawn born to this save gets an ancestry floor for. A cross-world save
    ///     gathers from every loaded world rather than listing them, so it does not dangle when
    ///     a shard mod is absent.
    /// </summary>
    /// <returns>The Shards that world grants an ancestry floor for, gathered from every loaded world on a cross-world save. Empty when the world is null.</returns>
    public static List<ShardDef> AncestryShards(CosmereWorldDef? world) {
        if (world == null) return [];
        if (!world.crossWorld) return world.DefaultShardsFor(null);

        List<ShardDef> all = [];
        List<CosmereWorldDef> worlds = DefDatabase<CosmereWorldDef>.AllDefsListForReading;
        for (int i = 0; i < worlds.Count; i++) {
            if (worlds[i].crossWorld) continue;
            for (int j = 0; j < worlds[i].nativeShards.Count; j++) {
                if (!all.Contains(worlds[i].nativeShards[j])) all.Add(worlds[i].nativeShards[j]);
            }
        }

        return all;
    }

    /// <summary>
    ///     What a world switches on at game start. A cross-world save takes each other world's
    ///     own default set, which keeps every set internally conflict-free.
    /// </summary>
    /// <returns>The Shards the save starts with, pooled from every loaded world on a cross-world save. Empty when the world is null.</returns>
    public static List<ShardDef> StartingShards(CosmereWorldDef? world, EraDef? era) {
        if (world == null) return [];
        if (!world.crossWorld) return world.DefaultShardsFor(era);

        List<ShardDef> all = [];
        List<CosmereWorldDef> worlds = DefDatabase<CosmereWorldDef>.AllDefsListForReading;
        for (int i = 0; i < worlds.Count; i++) {
            if (worlds[i].crossWorld) continue;
            List<ShardDef> defaults = worlds[i].DefaultShardsFor(era);
            for (int j = 0; j < defaults.Count; j++) {
                if (!all.Contains(defaults[j])) all.Add(defaults[j]);
            }
        }

        return all;
    }

    /// <summary>
    ///     Works out which world the running scenario is set on and commits it. Must be called
    ///     before WorldGenerator.GenerateWorld - a WorldGenStep that reads the world during
    ///     generation, such as Scadrial's Ashmounts, sees null otherwise.
    /// </summary>
    /// <remarks>
    ///     The page path commits when the player picks. The two page-less paths - a quickstart
    ///     and the dev quicktest - both set their Shards *after* generating the world, so they
    ///     have to call this themselves at the right point.
    /// </remarks>
    /// <returns>The world it committed to: the one the scenario implies, else the cross-world sentinel, else the first world in list order. Null when no worlds are loaded.</returns>
    public static CosmereWorldDef? SeedFromScenario() {
        List<CosmereWorldDef> worlds = All;
        if (worlds.Count == 0) return null;

        // worlds[0] used to be the fallback; a shard-less scenario silently became scadrial.
        CosmereWorldDef? inferred = InferFromScenario(worlds) ?? Sentinel(worlds) ?? worlds[0];
        Set(inferred);
        return inferred;
    }

    private static CosmereWorldDef? Sentinel(List<CosmereWorldDef> worlds) {
        for (int i = 0; i < worlds.Count; i++) {
            if (worlds[i].crossWorld) return worlds[i];
        }

        return null;
    }

    /// <summary>
    ///     The world that permits every Shard the scenario declares. A set spanning two worlds
    ///     matches only the cross-world sentinel, which is what those scenarios want.
    /// </summary>
    /// <returns>The world that permits every Shard the scenario declares, the cross-world sentinel when no single world does, or null when the scenario declares no Shards.</returns>
    public static CosmereWorldDef? InferFromScenario(List<CosmereWorldDef>? worlds = null) {
        worlds ??= All;

        List<string>? declared = ScenarioDefUtility.CurrentShards?.shards;
        if (declared is not { Count: > 0 }) return null;

        CosmereWorldDef? sentinel = null;

        for (int i = 0; i < worlds.Count; i++) {
            if (worlds[i].crossWorld) {
                sentinel = worlds[i];
                continue;
            }

            bool all = true;
            for (int j = 0; j < declared.Count; j++) {
                if (!Permits(worlds[i], declared[j])) {
                    all = false;
                    break;
                }
            }

            if (all) return worlds[i];
        }

        return sentinel;
    }

    private static bool Permits(CosmereWorldDef world, string shardName) {
        for (int i = 0; i < world.nativeShards.Count; i++) {
            if (world.nativeShards[i].defName == shardName) return true;
        }

        return false;
    }
}
