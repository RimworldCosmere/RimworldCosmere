using System.Collections.Generic;
using Cosmere.Core.Comp.Game;
using Cosmere.Core.Def;
using RimWorld.Planet;
using Verse;

namespace Cosmere.Core.Util;

/// <summary>
///     Whether a named phenomenon should be happening.
/// </summary>
/// <remarks>
///     Two questions in one place. On a normal world it is "am I on that world, and does a Shard
///     that causes this still exist" - highstorms need Roshar and Honor, both. On the cross-world
///     save there is no single world to ask about, so the player says which phenomena they want
///     and only the Shard requirement remains.
/// </remarks>
public static class FeatureUtility {
    public static bool IsActive(CosmereFeatureDef? feature) {
        if (feature == null) return false;

        if (feature.anyOfShards.Count > 0 && !ShardUtility.AreAnyEnabled(feature.anyOfShards.ToArray())) {
            return false;
        }

        CosmereWorldDef? current = WorldUtility.Primary;

        // no world chosen yet (early load, or a save predating world selection): fall back to Shard.
        if (current == null) return true;

        if (current.crossWorld) return IsChosen(feature);

        return feature.world == null || feature.world == current;
    }

    /// <summary>Whether the feature runs on this map. A map on no world runs only features bound to no world.</summary>
    /// <returns>True when the feature's Shards are enabled and the map's world allows it.</returns>
    public static bool IsActive(CosmereFeatureDef? feature, Map? map) {
        return IsActiveOn(feature, WorldUtility.For(map));
    }

    /// <summary>Whether the feature runs where this pawn is. A pawn on no world runs only features bound to no world.</summary>
    /// <returns>True when the feature's Shards are enabled and the pawn's world allows it.</returns>
    public static bool IsActive(CosmereFeatureDef? feature, Pawn? pawn) {
        return IsActiveOn(feature, WorldUtility.For(pawn));
    }

    /// <summary>Whether the feature runs on this tile. A tile on no world runs only features bound to no world.</summary>
    /// <returns>True when the feature's Shards are enabled and the tile's world allows it.</returns>
    public static bool IsActive(CosmereFeatureDef? feature, PlanetTile tile) {
        return IsActiveOn(feature, WorldUtility.For(tile));
    }

    private static bool IsActiveOn(CosmereFeatureDef? feature, CosmereWorldDef? here) {
        if (feature == null) return false;

        if (feature.anyOfShards.Count > 0 && !ShardUtility.AreAnyEnabled(feature.anyOfShards.ToArray())) {
            return false;
        }

        if (here == null) return feature.world == null;
        if (here.crossWorld) return IsChosen(feature);

        return feature.world == null || feature.world == here;
    }

    /// <summary>Whether the player has this switched on, defaulting to the def's own answer.</summary>
    /// <returns>The player's override for this feature, or the def's own default when they have not set one.</returns>
    public static bool IsChosen(CosmereFeatureDef feature) {
        CosmereWorld? comp = WorldUtility.Component;
        if (comp == null) return feature.enabledByDefault;

        return comp.featureOverrides.TryGetValue(feature.defName, out bool chosen)
            ? chosen
            : feature.enabledByDefault;
    }

    public static void Set(CosmereFeatureDef feature, bool enabled) {
        CosmereWorld? comp = WorldUtility.Component;
        if (comp == null) return;

        comp.featureOverrides[feature.defName] = enabled;
    }

    /// <summary>Gets every feature, in author-declared order.</summary>
    public static List<CosmereFeatureDef> All {
        get {
            List<CosmereFeatureDef> features = [..DefDatabase<CosmereFeatureDef>.AllDefsListForReading];
            features.SortBy(f => f.listOrder, f => f.defName);
            return features;
        }
    }
}
