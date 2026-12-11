using System.Collections.Generic;
using Cosmere.Core.Def;
using Cosmere.Core.Util;
using Cosmere.Pickle.Lookup;
using InterstellarFramework.Worldgen;
using RimWorks.Pickle;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class FactionWorldSteps {
    [Then("the world has a faction from the world {string}")]
    public static void AssertHasFactionFrom(PickleContext ctx, string world) {
        List<string> from = FactionsFrom(world);

        CosmereLookup.AssertThat(
            ctx,
            from.Count > 0,
            $"the world should have a faction from the world '{world}'",
            DescribeFactions);
    }

    [Then("the world has no faction from the world {string}")]
    public static void AssertHasNoFactionFrom(PickleContext ctx, string world) {
        List<string> from = FactionsFrom(world);

        CosmereLookup.AssertThat(
            ctx,
            from.Count == 0,
            $"the world should have no faction from the world '{world}'",
            () => $"it has {string.Join(", ", from)}");
    }

    /// <summary>Asks ISF's settlement placement whether the faction may settle the layer the colony map is on.</summary>
    [Then("the faction {string} may build a settlement on the colony's layer")]
    public static void AssertMaySettle(PickleContext ctx, string faction) {
        bool allowed = AllowedOnColonyLayer(ctx, faction);

        CosmereLookup.AssertThat(
            ctx,
            allowed,
            $"the faction '{faction}' should be able to build a settlement on the colony's layer",
            () => "it may not");
    }

    [Then("the faction {string} may not build a settlement on the colony's layer")]
    public static void AssertMayNotSettle(PickleContext ctx, string faction) {
        bool allowed = AllowedOnColonyLayer(ctx, faction);

        CosmereLookup.AssertThat(
            ctx,
            !allowed,
            $"the faction '{faction}' should not be able to build a settlement on the colony's layer",
            () => "it may");
    }

    private static bool AllowedOnColonyLayer(PickleContext ctx, string faction) {
        FactionDef def = CosmereLookup.RequireDef<FactionDef>(faction);
        Map? map = Find.Maps.FirstOrDefault(m => m.IsPlayerHome);
        ctx.Require(map != null, "the save has no colony map; tag the feature with @quickstart:");

        PlanetLayer layer = map!.Tile.Layer;
        return WorldGenStepPlanetSettlements.AllowedOn(layer, def);
    }

    private static List<string> FactionsFrom(string world) {
        List<string> from = [];
        List<Faction> all = Find.FactionManager.AllFactionsListForReading;
        for (int i = 0; i < all.Count; i++) {
            CosmereWorldDef? home = WorldUtility.WorldForFaction(all[i].def);
            if (home?.defName == world) from.Add(all[i].def.defName);
        }

        return from;
    }

    private static string DescribeFactions() {
        List<string> names = [];
        List<Faction> all = Find.FactionManager.AllFactionsListForReading;
        for (int i = 0; i < all.Count; i++) names.Add(all[i].def.defName);
        return $"it has {string.Join(", ", names)}";
    }
}
