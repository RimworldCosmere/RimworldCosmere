using System;
using Cosmere.Core.Def;
using Cosmere.Pickle.Lookup;
using InterstellarFramework.Planets;
using RimWorks.Pickle;
using Verse;
using BodyDef = InterstellarFramework.SystemView.BodyDef;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class SystemSteps {
    [Then("the star system {string} has the body {string}")]
    public static void AssertSystemHasBody(PickleContext ctx, string system, string body) {
        BodyDef def = RequireBody(body);

        CosmereLookup.AssertThat(
            ctx,
            def.system == system,
            $"body '{body}' should belong to the star system '{system}'",
            () => $"it belongs to '{def.system}'");
    }

    /// <summary>Passes for a planet that is not decorative and has a layer with surface tiles. Reads the def only.</summary>
    [Then("the body {string} can be settled")]
    public static void AssertCanBeSettled(PickleContext ctx, string body) {
        BodyDef def = RequireBody(body);

        CosmereLookup.AssertThat(
            ctx,
            CanBeSettled(def),
            $"body '{body}' should be settleable",
            () => DescribeSettling(def));
    }

    [Then("the body {string} cannot be settled")]
    public static void AssertCannotBeSettled(PickleContext ctx, string body) {
        BodyDef def = RequireBody(body);

        CosmereLookup.AssertThat(
            ctx,
            !CanBeSettled(def),
            $"body '{body}' should not be settleable",
            () => DescribeSettling(def));
    }

    [Then("the body {string} has the parent {string}")]
    public static void AssertOrbits(PickleContext ctx, string body, string parent) {
        BodyDef def = RequireBody(body);

        CosmereLookup.AssertThat(
            ctx,
            def.parent == parent,
            $"body '{body}' should orbit '{parent}'",
            () => $"its parent is '{(def.parent.NullOrEmpty() ? "the system root" : def.parent)}'");
    }

    [Then("the world {string} is on the planet {string}")]
    public static void AssertWorldOnPlanet(PickleContext ctx, string world, string planet) {
        CosmereWorldDef def = CosmereLookup.RequireDef<CosmereWorldDef>(world);

        CosmereLookup.AssertThat(
            ctx,
            def.planet?.defName == planet,
            $"world '{world}' should be on the planet '{planet}'",
            () => $"its planet is '{def.planet?.defName ?? "none"}'");
    }

    /// <summary>Reads the layers on the PlanetDef. A layer dropped at load by its MayRequire is not there.</summary>
    [Then("the planet {string} has the layer {string}")]
    public static void AssertPlanetHasLayer(PickleContext ctx, string planet, string layer) {
        BodyDef def = RequireBody(planet);
        ctx.Require(def is PlanetDef, $"'{planet}' is a {def.GetType().Name}, not a planet");
        List<PlanetLayerSpec> layers = ((PlanetDef)def).layers;

        bool found = false;
        for (int i = 0; i < layers.Count; i++) {
            if (layers[i].layerDef == layer) found = true;
        }

        CosmereLookup.AssertThat(
            ctx,
            found,
            $"planet '{planet}' should have the layer '{layer}'",
            () => DescribeSettling(def));
    }

    private static BodyDef RequireBody(string defName) {
        return BodyDef.Named<BodyDef>(defName)
            ?? throw new InvalidOperationException($"no BodyDef named '{defName}'");
    }

    private static bool CanBeSettled(BodyDef def) {
        if (def is not PlanetDef planet || planet.decorative) return false;

        for (int i = 0; i < planet.layers.Count; i++) {
            if (planet.layers[i].ResolvedDef?.SurfaceTiles == true) return true;
        }

        return false;
    }

    private static string DescribeSettling(BodyDef def) {
        if (def is not PlanetDef planet) return $"'{def.defName}' is a {def.GetType().Name}, not a planet";

        List<string> layers = [];
        for (int i = 0; i < planet.layers.Count; i++) {
            PlanetLayerSpec spec = planet.layers[i];
            layers.Add($"{spec.layerDef} (surface tiles: {spec.ResolvedDef?.SurfaceTiles.ToString() ?? "unresolved"})");
        }

        return $"'{def.defName}' has decorative {planet.decorative}, layers [{string.Join(", ", layers)}]";
    }
}
