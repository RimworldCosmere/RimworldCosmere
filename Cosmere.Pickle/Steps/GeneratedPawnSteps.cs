using System.Collections.Generic;
using Cosmere.Core.Def;
using Cosmere.Core.Quest;
using Cosmere.Core.Util;
using Cosmere.Pickle.Lookup;
using RimWorks.Pickle;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class GeneratedPawnSteps {
    /// <summary>Reads the leaders world generation made for the factions of one world.</summary>
    [Then("every generated pawn leading a faction of the world {string} is of that world")]
    public static void AssertLeadersOfWorld(PickleContext ctx, string world) {
        CosmereWorldDef def = CosmereLookup.RequireDef<CosmereWorldDef>(world);
        List<string> checkedLeaders = [];
        List<string> offenders = [];
        List<string> skipped = [];

        List<Faction> all = Find.FactionManager.AllFactionsListForReading;
        for (int i = 0; i < all.Count; i++) {
            Faction faction = all[i];
            if (WorldUtility.WorldForFaction(faction.def) != def) {
                skipped.Add($"{faction.def.defName}: {WorldUtility.WorldForFaction(faction.def)?.defName ?? "none"}");
                continue;
            }

            Pawn? leader = faction.leader;
            if (leader?.genes == null || leader.RaceProps?.Humanlike != true) {
                skipped.Add($"{faction.def.defName}: {(leader == null ? "no leader" : leader.def.defName)}");
                continue;
            }

            XenotypeDef? xenotype = leader.genes.Xenotype;
            string entry = $"{faction.def.defName}: {xenotype?.defName ?? "none"}";
            checkedLeaders.Add(entry);
            if (xenotype == null || !def.xenotypes.Contains(xenotype)) offenders.Add(entry);
        }

        ctx.Require(checkedLeaders.Count > 0, $"no faction of '{world}' has a humanlike leader to check. skipped: {string.Join(", ", skipped)}");

        CosmereLookup.AssertThat(
            ctx,
            offenders.Count == 0,
            $"every leader of a faction of '{world}' should have a xenotype of that world",
            () => $"these do not: {string.Join(", ", offenders)}");
    }

    [Then("a generated pawn may be offered the quest {string}")]
    public static void AssertQuestOpen(PickleContext ctx, string quest) {
        bool eligible = EligibleForGeneratedPawn(ctx, quest);

        CosmereLookup.AssertThat(
            ctx,
            eligible,
            $"a generated pawn should be able to receive the quest '{quest}'",
            () => "the quest is not eligible");
    }

    [Then("a generated pawn may not be offered the quest {string}")]
    public static void AssertQuestClosed(PickleContext ctx, string quest) {
        bool eligible = EligibleForGeneratedPawn(ctx, quest);

        CosmereLookup.AssertThat(
            ctx,
            !eligible,
            $"a generated pawn should not be able to receive the quest '{quest}'",
            () => "the quest is eligible");
    }

    private static bool EligibleForGeneratedPawn(PickleContext ctx, string quest) {
        CosmereQuestDef def = CosmereLookup.RequireDef<CosmereQuestDef>(quest);
        CosmereQuestManager? manager = Current.Game?.GetComponent<CosmereQuestManager>();
        ctx.Require(manager != null, "no game is loaded, so there is no CosmereQuestManager to ask");

        Pawn pawn = PawnGenerator.GeneratePawn(PawnKindDefOf.Colonist, Faction.OfPlayer);
        try {
            return CosmereQuestEligibility.IsEligible(def.ToCandidate(), manager!.BuildWorldState(pawn.MapHeld ?? Find.AnyPlayerHomeMap, pawn));
        } finally {
            Find.WorldPawns.PassToWorld(pawn, PawnDiscardDecideMode.Discard);
        }
    }
}
