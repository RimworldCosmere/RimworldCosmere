using Cosmere.Core.Def;
using Cosmere.Core.Util;
using Cosmere.Pickle.Lookup;
using RimWorks.Pickle;
using RimWorld;
using RimWorld.Planet;
using Verse;
using GeneUtility = Cosmere.System.Scadrial.Util.GeneUtility;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class BirthRollSteps {
    [Then("the birth roll is on for a pawn generated on the colony's tile")]
    public static void AssertBirthRollOn(PickleContext ctx) {
        CosmereWorldDef? world = WorldUtility.ForGeneratedPawn(ColonyMap(ctx).Tile);

        CosmereLookup.AssertThat(
            ctx,
            GeneUtility.BirthRollOn(world),
            "a pawn generated on the colony's tile should roll for Allomancy and Feruchemy",
            () => $"the birth roll is off on '{world?.defName ?? "no world"}'");
    }

    [Then("the birth roll is off for a pawn generated on the colony's tile")]
    public static void AssertBirthRollOff(PickleContext ctx) {
        CosmereWorldDef? world = WorldUtility.ForGeneratedPawn(ColonyMap(ctx).Tile);

        CosmereLookup.AssertThat(
            ctx,
            !GeneUtility.BirthRollOn(world),
            "a pawn generated on the colony's tile should not roll for Allomancy or Feruchemy",
            () => $"the birth roll is on for '{world?.defName ?? "no world"}'");
    }

    [Then("a pawn generated on the colony's tile with no faction has a xenotype of the world {string}")]
    public static void AssertXenotypeOfWorld(PickleContext ctx, string world) {
        CosmereWorldDef def = CosmereLookup.RequireDef<CosmereWorldDef>(world);
        XenotypeDef? xenotype = XenotypeOfFactionlessPawn(ctx);

        CosmereLookup.AssertThat(
            ctx,
            xenotype != null && def.xenotypes.Contains(xenotype),
            $"a factionless pawn generated on the colony's tile should have a xenotype of '{world}'",
            () => $"it is '{xenotype?.defName ?? "none"}'");
    }

    [Then("a pawn generated on the colony's tile with no faction has a xenotype of no world")]
    public static void AssertXenotypeOfNoWorld(PickleContext ctx) {
        XenotypeDef? xenotype = XenotypeOfFactionlessPawn(ctx);
        CosmereWorldDef? owner = WorldUtility.WorldForXenotype(xenotype);

        CosmereLookup.AssertThat(
            ctx,
            owner == null,
            "a factionless pawn generated on the colony's tile should have a xenotype of no world",
            () => $"it is '{xenotype?.defName}', of '{owner?.defName}'");
    }

    private static XenotypeDef? XenotypeOfFactionlessPawn(PickleContext ctx) {
        Pawn pawn = PawnGenerator.GeneratePawn(
            new PawnGenerationRequest(
                PawnKindDefOf.Colonist,
                faction: null,
                tile: ColonyMap(ctx).Tile,
                forceGenerateNewPawn: true,
                canGeneratePawnRelations: false
            )
        );
        try {
            return pawn.genes?.Xenotype;
        } finally {
            Find.WorldPawns.PassToWorld(pawn, PawnDiscardDecideMode.Discard);
        }
    }

    private static Map ColonyMap(PickleContext ctx) {
        Map? map = Find.Maps.FirstOrDefault(m => m.IsPlayerHome);
        ctx.Require(map != null, "the save has no colony map; tag the feature with @quickstart:");
        return map!;
    }
}
