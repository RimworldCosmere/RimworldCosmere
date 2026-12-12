using System;
using Cosmere.Pickle.Lookup;
using InterstellarFramework.Planets;
using InterstellarFramework.Sky;
using InterstellarFramework.Sky.Data;
using RimWorks.Pickle;
using Verse;

namespace Cosmere.Pickle.Steps;

/// <summary>Reads a planet's day and year through <see cref="PlanetClocks.For(Planet)" />, the clock that ISF's GenDate patch runs the game on.</summary>
[PickleSteps]
public static class CalendarSteps {
    [Then("the colony's calendar has a {float} hour day")]
    public static void AssertColonyDay(PickleContext ctx, float hours) {
        AssertDay(ctx, ColonyPlanet(ctx), "the colony's planet", hours);
    }

    [Then("the colony's calendar has a {float} day year")]
    public static void AssertColonyYear(PickleContext ctx, float days) {
        AssertYear(ctx, ColonyPlanet(ctx), "the colony's planet", days);
    }

    [Then("the calendar of the planet {string} has a {float} hour day")]
    public static void AssertPlanetDay(PickleContext ctx, string planet, float hours) {
        AssertDay(ctx, PlanetOf(ctx, planet), $"planet '{planet}'", hours);
    }

    [Then("the calendar of the planet {string} has a {float} day year")]
    public static void AssertPlanetYear(PickleContext ctx, string planet, float days) {
        AssertYear(ctx, PlanetOf(ctx, planet), $"planet '{planet}'", days);
    }

    private static void AssertDay(PickleContext ctx, Planet planet, string what, float expected) {
        float actual = PlanetClocks.For(planet).DayLengthHours;

        CosmereLookup.AssertThat(
            ctx,
            Near(actual, expected),
            $"{what} should run a {expected} hour day",
            () => $"its clock reads {actual} hours");
    }

    private static void AssertYear(PickleContext ctx, Planet planet, string what, float expected) {
        PlanetClock clock = PlanetClocks.For(planet);
        float actual = clock.YearDays;

        CosmereLookup.AssertThat(
            ctx,
            Near(actual, expected),
            $"{what} should run a {expected} day year",
            () => $"its clock reads {actual} days, orbit {clock.OrbitPeriodDays} days");
    }

    private static bool Near(float actual, float expected) {
        float tolerance = Math.Max(0.005f * Math.Abs(expected), 0.01f);
        return Math.Abs(actual - expected) <= tolerance;
    }

    private static Planet ColonyPlanet(PickleContext ctx) {
        Map? map = Find.Maps.FirstOrDefault(m => m.IsPlayerHome);
        ctx.Require(map != null, "the save has no colony map; tag the feature with @quickstart:");

        Planet? planet = PlanetContext.For(map!);
        ctx.Require(planet != null, "the colony map is on no planet");
        return planet!;
    }

    private static Planet PlanetOf(PickleContext ctx, string defName) {
        IReadOnlyList<Planet> all = Interstellar.All;
        for (int i = 0; i < all.Count; i++) {
            if (all[i].def?.defName == defName) return all[i];
        }

        ctx.Require(false, $"no live planet has the def '{defName}'");
        return null!;
    }
}
