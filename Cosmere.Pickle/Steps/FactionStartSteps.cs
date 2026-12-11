using System;
using System.Collections.Generic;
using Cosmere.Core.Util;
using Cosmere.Pickle.Lookup;
using InterstellarFramework.Planets;
using InterstellarFramework.SystemView;
using InterstellarFramework.SystemView.Data;
using RimWorks.Pickle;
using RimWorld;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class FactionStartSteps {
    [When("a new game's faction list is built for the scenario {string} on its own start")]
    public static void BuildOnOwnStart(PickleContext ctx, string scenario) {
        Build(ctx, scenario, null);
    }

    [When("a new game's faction list is built for the scenario {string} with the start moved to {string}")]
    public static void BuildOnMovedStart(PickleContext ctx, string scenario, string body) {
        Build(ctx, scenario, body);
    }

    [Then("that new game's faction list offers no faction that can settle")]
    public static void AssertOffersNoSettlingFaction(PickleContext ctx) {
        OfferedFactions record = RequireRecord(ctx);

        CosmereLookup.AssertThat(
            ctx,
            record.Settling.Count == 0,
            $"the faction list for a start on '{record.Start}' should offer no faction that can settle",
            () => $"it offers {string.Join(", ", record.Settling)}");
    }

    [Then("that new game's faction list offers a faction from the world {string}")]
    public static void AssertOffersFactionFrom(PickleContext ctx, string world) {
        OfferedFactions record = RequireRecord(ctx);
        bool found = false;
        for (int i = 0; i < record.Settling.Count; i++) {
            if (WorldUtility.WorldForDefName(record.Settling[i])?.defName == world) found = true;
        }

        CosmereLookup.AssertThat(
            ctx,
            found,
            $"the faction list for a start on '{record.Start}' should offer a faction from the world '{world}'",
            () => $"it offers {(record.Settling.Count == 0 ? "no faction that can settle" : string.Join(", ", record.Settling))}");
    }

    private static void Build(PickleContext ctx, string scenario, string? body) {
        ScenarioDef def = CosmereLookup.RequireDef<ScenarioDef>(scenario);
        if (body != null) CosmereLookup.RequireDef<PlanetDef>(body);
        ctx.Require(PlanetContext.Home == null, "a planet is registered already; run this feature without a quickstart tag");

        List<FactionDef> defs = DefDatabase<FactionDef>.AllDefsListForReading;
        bool[] displayed = new bool[defs.Count];
        for (int i = 0; i < defs.Count; i++) displayed[i] = defs[i].displayInFactionSelection;

        Game? before = Current.Game;
        try {
            Current.Game = new Game { InitData = new GameInitData(), Scenario = def.scenario };
            SystemDraftComponent.SeedFrom(def);

            SystemDraft? draft = SystemDraftComponent.Active;
            ctx.Require(draft != null && draft.Entries.Count > 0, $"the scenario '{scenario}' seeded no star system");
            if (body != null) {
                int at = draft!.Entries.FindIndex(entry => entry.defName == body);
                ctx.Require(at >= 0, $"the star system of '{scenario}' has no row for '{body}'");
                draft.StartIndex = at;
            }

            List<string> settling = [];
            foreach (FactionDef faction in FactionGenerator.ConfigurableFactions) {
                if (faction.isPlayer || faction.hidden || !faction.displayInFactionSelection) continue;
                settling.Add(faction.defName);
            }

            ctx.Set(new OfferedFactions(draft!.Entries[draft.StartIndex].defName, settling));
        } finally {
            Current.Game = before;
            for (int i = 0; i < defs.Count; i++) defs[i].displayInFactionSelection = displayed[i];
        }
    }

    private static OfferedFactions RequireRecord(PickleContext ctx) {
        try {
            return ctx.Get<OfferedFactions>();
        } catch (InvalidOperationException) {
            ctx.Require(false, "no faction list was built; run 'a new game's faction list is built for the scenario ...' first");
            throw;
        }
    }

    private sealed record OfferedFactions(string Start, List<string> Settling);
}
