using System;
using Cosmere.Pickle.Lookup;
using InterstellarFramework.Planets;
using InterstellarFramework.SystemView;
using InterstellarFramework.SystemView.Data;
using RimWorks.Pickle;
using RimWorld;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class ScenarioSystemSteps {
    [When("the first config pages are built for the scenario {string}")]
    public static void BuildForScenario(PickleContext ctx, string scenario) {
        Build(ctx, CosmereLookup.RequireDef<ScenarioDef>(scenario).scenario);
    }

    [When("the first config pages are built for an editor copy of the scenario {string}")]
    public static void BuildForEditorCopy(PickleContext ctx, string scenario) {
        Build(ctx, CosmereLookup.RequireDef<ScenarioDef>(scenario).scenario.CopyForEditing());
    }

    [When("the first config pages are built for a renamed editor copy of the scenario {string}")]
    public static void BuildForRenamedCopy(PickleContext ctx, string scenario) {
        Scenario copy = CosmereLookup.RequireDef<ScenarioDef>(scenario).scenario.CopyForEditing();
        copy.name = $"{copy.name} (renamed copy)";
        Build(ctx, copy);
    }

    [Then("the first config pages seeded the star system {string}")]
    public static void AssertSystem(PickleContext ctx, string system) {
        SeededDraft seeded = RequireRecord(ctx);

        CosmereLookup.AssertThat(
            ctx,
            seeded.System == system,
            $"the first config pages should seed the star system '{system}'",
            () => $"they seeded {seeded.System ?? "no star system"}");
    }

    [Then("the first config pages start on the planet {string}")]
    public static void AssertStart(PickleContext ctx, string planet) {
        SeededDraft seeded = RequireRecord(ctx);

        CosmereLookup.AssertThat(
            ctx,
            seeded.Start == planet,
            $"the first config pages should start on the planet '{planet}'",
            () => $"they start on {seeded.Start ?? "no planet"}");
    }

    private static void Build(PickleContext ctx, Scenario scenario) {
        ctx.Require(PlanetContext.Home == null, "a planet is registered already; run this feature without a quickstart tag");

        Game? before = Current.Game;
        try {
            Current.Game = new Game { InitData = new GameInitData(), Scenario = scenario };
            scenario.PreConfigure();
            scenario.GetFirstConfigPage();

            SystemDraft? draft = SystemDraftComponent.Active;
            bool seeded = draft != null && draft.Entries.Count > 0;
            ctx.Set(new SeededDraft(
                seeded ? draft!.SystemDefName : null,
                seeded ? draft!.Entries[draft.StartIndex].defName : null));
        } finally {
            Current.Game = before;
        }
    }

    private static SeededDraft RequireRecord(PickleContext ctx) {
        try {
            return ctx.Get<SeededDraft>();
        } catch (InvalidOperationException) {
            ctx.Require(false, "no config pages were built; run 'the first config pages are built for ...' first");
            throw;
        }
    }

    private sealed record SeededDraft(string? System, string? Start);
}
