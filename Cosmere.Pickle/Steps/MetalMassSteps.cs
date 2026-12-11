using System;
using Cosmere.Pickle.Lookup;
using RimWorks.Pickle;
using RimWorld;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class MetalMassSteps {
    [Given("a {string} of {string} is built at \\({int}, {int}\\) for a metal mass reading")]
    public static void BuildingIsBuilt(PickleContext ctx, string defName, string stuffName, int x, int z) {
        Map? map = Find.CurrentMap;
        ctx.Require(map != null, "no map is loaded, so there is nowhere to build");

        ThingDef def = CosmereLookup.RequireDef<ThingDef>(defName);
        ThingDef stuff = CosmereLookup.RequireDef<ThingDef>(stuffName);
        IntVec3 cell = new IntVec3(x, 0, z);
        ctx.Require(cell.InBounds(map!), $"cell ({x}, {z}) is outside the map");
        ctx.Require(def.category == ThingCategory.Building, $"'{defName}' is not a building");

        GenSpawn.Spawn(ThingMaker.MakeThing(def, stuff), cell, map!, WipeMode.Vanish);
    }

    [Then("the metal mass reading of the building at \\({int}, {int}\\) gives it a Mass of {float}")]
    public static void MassIs(PickleContext ctx, int x, int z, float expected) {
        Building building = RequireBuilding(ctx, x, z);
        float mass = building.GetStatValue(StatDefOf.Mass);

        CosmereLookup.AssertThat(
            ctx,
            CosmereLookup.IsNear(mass, expected),
            $"the {building.LabelCap} at ({x}, {z}) should have a Mass of {expected}",
            () => $"it has a Mass of {mass}");
    }

    [Then("the metal mass reading of the building at \\({int}, {int}\\) gives it a Mass")]
    public static void MassIsRead(PickleContext ctx, int x, int z) {
        Building building = RequireBuilding(ctx, x, z);
        float mass = building.GetStatValue(StatDefOf.Mass);

        CosmereLookup.AssertThat(
            ctx,
            !float.IsNaN(mass) && !float.IsInfinity(mass),
            $"the {building.LabelCap} at ({x}, {z}) should have a finite Mass",
            () => $"it has a Mass of {mass}");
    }

    private static Building RequireBuilding(PickleContext ctx, int x, int z) {
        Map? map = Find.CurrentMap;
        ctx.Require(map != null, "no map is loaded, so there is no building to read");

        Building? building = new IntVec3(x, 0, z).GetFirstBuilding(map!);
        ctx.Require(building != null, $"no building stands at ({x}, {z})");

        return building!;
    }
}
