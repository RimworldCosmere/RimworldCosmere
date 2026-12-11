using System;
using System.Collections.Generic;
using Cosmere.Core.Def;
using Cosmere.Core.Util;
using Cosmere.Pickle.Lookup;
using InterstellarFramework.SystemView;
using InterstellarFramework.Worldgen;
using RimWorks.Pickle;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class FactionWorldSteps {
    /// <summary>Runs vanilla's new-game faction generation on the colony's layer with ISF's default list plus one NPC faction of another world, and records what it added.</summary>
    /// <remarks>A def the save already holds is left off the list, since a new game creates each def once.</remarks>
    [When("a new game's faction list with one faction of the world {string} is generated on the colony's layer")]
    public static void GenerateNewGameFactions(PickleContext ctx, string world) {
        CosmereWorldDef other = CosmereLookup.RequireDef<CosmereWorldDef>(world);
        FactionDef? outsider = FirstNpcFactionOf(other);
        ctx.Require(outsider != null, $"the world '{world}' has no NPC faction that is not hidden");

        Map? map = Find.Maps.FirstOrDefault(m => m.IsPlayerHome);
        ctx.Require(map != null, "the save has no colony map; tag the feature with @quickstart:");

        HashSet<Faction> before = [.. Find.FactionManager.AllFactionsListForReading];
        HashSet<FactionDef> held = [];
        foreach (Faction faction in before) held.Add(faction.def);
        ctx.Require(!held.Contains(outsider!), $"the save already holds the faction '{outsider!.defName}'");

        List<FactionDef> requested = SystemFactionCatalogue.Default();
        List<FactionDef> skipped = [];
        for (int i = requested.Count - 1; i >= 0; i--) {
            if (!held.Contains(requested[i])) continue;
            skipped.Add(requested[i]);
            requested.RemoveAt(i);
        }

        requested.Add(outsider!);
        FactionGenerator.GenerateFactionsIntoWorldLayer(map!.Tile.Layer, requested);

        List<FactionDef> added = [];
        List<Faction> all = Find.FactionManager.AllFactionsListForReading;
        for (int i = 0; i < all.Count; i++) {
            if (before.Contains(all[i]) || all[i].IsPlayer || all[i].Hidden) continue;
            added.Add(all[i].def);
        }

        ctx.Set(new NewGameFactions(requested, skipped, added));
    }

    [Then("that faction list added a faction from the world {string}")]
    public static void AssertAddedFactionFrom(PickleContext ctx, string world) {
        NewGameFactions record = RequireRecord(ctx);

        CosmereLookup.AssertThat(
            ctx,
            AddedFrom(record, world).Count > 0,
            $"the faction list should have added a faction from the world '{world}'",
            () => Describe(record));
    }

    [Then("that faction list added no faction from the world {string}")]
    public static void AssertAddedNoFactionFrom(PickleContext ctx, string world) {
        NewGameFactions record = RequireRecord(ctx);

        CosmereLookup.AssertThat(
            ctx,
            AddedFrom(record, world).Count == 0,
            $"the faction list should have added no faction from the world '{world}'",
            () => Describe(record));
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

    private static FactionDef? FirstNpcFactionOf(CosmereWorldDef world) {
        FactionDef? first = null;
        List<FactionDef> defs = DefDatabase<FactionDef>.AllDefsListForReading;
        for (int i = 0; i < defs.Count; i++) {
            FactionDef def = defs[i];
            if (def.isPlayer || def.hidden || WorldUtility.WorldForFaction(def) != world) continue;
            if (first == null || string.CompareOrdinal(def.defName, first.defName) < 0) first = def;
        }

        return first;
    }

    private static NewGameFactions RequireRecord(PickleContext ctx) {
        try {
            return ctx.Get<NewGameFactions>();
        } catch (InvalidOperationException) {
            ctx.Require(false, "no faction list was generated; run 'a new game's faction list with one faction of the world ... is generated on the colony's layer' first");
            throw;
        }
    }

    private static List<string> AddedFrom(NewGameFactions record, string world) {
        List<string> from = [];
        for (int i = 0; i < record.Added.Count; i++) {
            if (WorldUtility.WorldForFaction(record.Added[i])?.defName == world) from.Add(record.Added[i].defName);
        }

        return from;
    }

    private static string Describe(NewGameFactions record) {
        return $"the list was {Names(record.Requested)}; the save already held {Names(record.Skipped)}; it added {Names(record.Added)}";
    }

    private static string Names(List<FactionDef> defs) {
        List<string> names = [];
        for (int i = 0; i < defs.Count; i++) names.Add(defs[i].defName);
        return string.Join(", ", names);
    }

    private sealed record NewGameFactions(List<FactionDef> Requested, List<FactionDef> Skipped, List<FactionDef> Added);
}
