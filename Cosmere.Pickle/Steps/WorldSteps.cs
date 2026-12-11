using Cosmere.Core.Def;
using Cosmere.Core.Util;
using Cosmere.Pickle.Lookup;
using InterstellarFramework.Planets;
using RimWorks.Pickle;
using Verse;
using BodyDef = InterstellarFramework.SystemView.BodyDef;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class WorldSteps {
    private static Planet? swappedPlanet;

    private static PlanetDef? defBeforeSwap;

    [Then("the colony map is on the planet {string}")]
    public static void AssertColonyOnPlanet(PickleContext ctx, string planet) {
        Planet? here = PlanetContext.For(ColonyMap(ctx));

        CosmereLookup.AssertThat(
            ctx,
            here?.def?.defName == planet,
            $"the colony map should be on the planet '{planet}'",
            () => here == null ? "it is on no planet" : $"it is on '{here.def?.defName ?? "a planet with no def"}'");
    }

    [Then("the colony map is on the world {string}")]
    public static void AssertColonyOnWorld(PickleContext ctx, string world) {
        CosmereWorldDef? here = WorldUtility.For(ColonyMap(ctx));

        CosmereLookup.AssertThat(
            ctx,
            here?.defName == world,
            $"the colony map should be on the world '{world}'",
            () => $"it is on '{here?.defName ?? "no world"}'");
    }

    [Then("the colony map is on no Cosmere world")]
    public static void AssertColonyOnNoWorld(PickleContext ctx) {
        CosmereWorldDef? here = WorldUtility.For(ColonyMap(ctx));

        CosmereLookup.AssertThat(
            ctx,
            here == null,
            "the colony map should be on no Cosmere world",
            () => $"it is on '{here?.defName}'");
    }

    [Then("{string} is on the world {string}")]
    public static void AssertPawnOnWorld(PickleContext ctx, string nickname, string world) {
        CosmereWorldDef? here = WorldUtility.For(CosmereLookup.RequirePawn(ctx, nickname));

        CosmereLookup.AssertThat(
            ctx,
            here?.defName == world,
            $"'{nickname}' should be on the world '{world}'",
            () => $"they are on '{here?.defName ?? "no world"}'");
    }

    [Given("the colony's planet becomes {string}")]
    public static void SetColonyPlanet(PickleContext ctx, string planet) {
        PlanetDef? def = BodyDef.Named<PlanetDef>(planet);
        ctx.Require(def != null, $"no PlanetDef named '{planet}'");
        SwapColonyPlanet(ctx, def!);
    }

    /// <summary>Gives the planet under the colony map <paramref name="def" /> until the scenario ends.</summary>
    /// <param name="ctx">The scenario's context.</param>
    /// <param name="def">The def the colony's planet takes.</param>
    public static void SwapColonyPlanet(PickleContext ctx, PlanetDef def) {
        Planet? planet = PlanetContext.For(ColonyMap(ctx));
        ctx.Require(planet != null, "the colony map is on no planet, so there is no def to swap");

        if (swappedPlanet == null) {
            swappedPlanet = planet;
            defBeforeSwap = planet!.def;
        }

        planet!.def = def;
    }

    /// <summary>Puts back the def the colony's planet had before the scenario swapped it.</summary>
    [AfterScenario]
    public static void RestoreColonyPlanet() {
        if (swappedPlanet == null) return;

        swappedPlanet.def = defBeforeSwap;
        swappedPlanet = null;
        defBeforeSwap = null;
    }

    private static Map ColonyMap(PickleContext ctx) {
        Map? map = Find.Maps.FirstOrDefault(m => m.IsPlayerHome);
        ctx.Require(map != null, "the save has no colony map; tag the feature with @quickstart:");
        return map!;
    }
}
