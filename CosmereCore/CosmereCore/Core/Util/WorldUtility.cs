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

public static class WorldUtility {
    public static CosmereWorld? Component => Verse.Current.Game?.GetComponent<CosmereWorld>();

    /// <summary>The world a map is on. Null when its planet belongs to no world.</summary>
    /// <returns>The world whose planet holds the map, or null for a null map or a planet no world points at.</returns>
    public static CosmereWorldDef? For(Map? map) {
        if (map == null) return null;

        Planet? planet = PlanetContext.For(map);
        if (planet != null && IsUnseeded(planet) && map.IsPlayerHome && Component?.mapsReportedUnseeded.Add(map.uniqueID) == true) {
            Log.Error($"The colony map {map} is on {planet.def?.defName ?? "a planet with no def"}. The start was never seeded with a star system.");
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

        return ForStartPlanet();
    }

    /// <summary>The world a planet is. Null for a planet with no def, or one no world points at.</summary>
    /// <returns>The world whose <see cref="CosmereWorldDef.planet" /> is the planet's def, or null.</returns>
    public static CosmereWorldDef? For(Planet? planet) {
        return ForPlanetDef(planet?.def);
    }

    /// <summary>The world of the start planet on the Create System draft, which is what generates first.</summary>
    /// <returns>The world whose planet the draft starts on, or null when there is no draft or its start planet belongs to no world.</returns>
    public static CosmereWorldDef? ForStartPlanet() {
        return ForPlanetDef(StartPlanetDef());
    }

    /// <summary>The def of the start planet on the Create System draft.</summary>
    /// <returns>The start row's <see cref="PlanetDef" />, or null when there is no draft or its start row is no planet.</returns>
    public static PlanetDef? StartPlanetDef() {
        SystemDraft? draft = SystemDraftComponent.Active;
        if (draft == null || draft.StartIndex < 0 || draft.StartIndex >= draft.Entries.Count) return null;

        return SystemBodyDef.Named<PlanetDef>(draft.Entries[draft.StartIndex].defName);
    }

    /// <summary>The world of a pawn generated on the tile. Without a valid tile, the installed planet's world, else the start planet's.</summary>
    /// <returns>The world of that place, or null when it belongs to no world.</returns>
    public static CosmereWorldDef? ForGeneratedPawn(PlanetTile? tile) {
        if (tile is { Valid: true }) return For(tile.Value);
        if (PlanetContext.Installed != null) return For(PlanetContext.Installed);

        return For(PlanetTile.Invalid);
    }

    internal static CosmereWorldDef? ForPlanetDef(PlanetDef? def) {
        if (def == null) return null;

        List<CosmereWorldDef> worlds = DefDatabase<CosmereWorldDef>.AllDefsListForReading;
        for (int i = 0; i < worlds.Count; i++) {
            if (worlds[i].planet == def) return worlds[i];
        }

        return null;
    }

    private static bool IsUnseeded(Planet planet) {
        return planet.def == null || planet.def.defName == SystemTemplatePlan.HomeworldDefName;
    }

    /// <summary>Gets every world whose mod is loaded, in author-declared order.</summary>
    public static List<CosmereWorldDef> All {
        get {
            List<CosmereWorldDef> worlds = [..DefDatabase<CosmereWorldDef>.AllDefsListForReading];
            worlds.SortBy(w => w.listOrder, w => w.defName);
            return worlds;
        }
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

    /// <summary>Whether content of <paramref name="world" /> runs on the world <paramref name="here" />.</summary>
    /// <returns>True when <paramref name="here" /> is that world or the cross-world planet. False when either world is null.</returns>
    public static bool IsActiveOn(CosmereWorldDef? world, CosmereWorldDef? here) {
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
}
