using System.Reflection;
using Cosmere.Core.Util;
using Cosmere.Pickle.Lookup;
using Cosmere.System.Roshar.Comp.Game;
using Cosmere.System.Roshar.Surgebinding.Hediff;
using RimWorks.Pickle;
using RimWorld;
using Verse;
using RecordDefOf = Cosmere.System.Roshar.RecordDefOf;
using SkillDefOf = RimWorld.SkillDefOf;

namespace Cosmere.Pickle.Steps;

/// <summary>Shard gates on something that happens at a place. Each one also asks the world of
/// that place, so a Shard enabled on a colony of another world brings nothing.</summary>
[PickleSteps]
public static class ShardGateSteps {
    private const int NightwatcherMedicine = 8;
    private const int NightwatcherRescues = 6;

    private static readonly FieldInfo LastCheckTick =
        typeof(BondsmithCallingChecker).GetField("lastCheckTick", BindingFlags.NonPublic | BindingFlags.Instance)!;

    [Given("{string} is ready for a Bondsmith calling at the Shard gate")]
    public static void ReadyForCalling(PickleContext ctx, string nickname) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);
        ctx.Require(pawn.skills != null && pawn.records != null, $"'{nickname}' has no skills or records");

        pawn.skills!.GetSkill(SkillDefOf.Medicine).Level = NightwatcherMedicine;
        pawn.records!.AddTo(RecordDefOf.Cosmere_Roshar_Record_PawnsRescued, NightwatcherRescues);
    }

    /// <summary>Runs the daily Bondsmith calling check now, as if a day had passed since the last one.</summary>
    /// <param name="ctx">The scenario's context.</param>
    [When("the Bondsmith calling reaches the Shard gate")]
    public static void RunCallingCheck(PickleContext ctx) {
        BondsmithCallingChecker? checker = Current.Game.GetComponent<BondsmithCallingChecker>();
        ctx.Require(checker != null, "the game has no BondsmithCallingChecker");

        LastCheckTick.SetValue(checker, -1);
        checker!.GameComponentTick();
    }

    [Then("the Shard gate lets a Bondsmith calling through")]
    public static void AssertCalled(PickleContext ctx) {
        Map map = ColonyMap(ctx);
        string? called = CalledPawn(map);

        CosmereLookup.AssertThat(
            ctx,
            called != null,
            "a colonist on the colony map should hear a Bondsmith calling",
            () => $"no colonist did; {DescribePlace(ctx, map)}");
    }

    [Then("the Shard gate holds back every Bondsmith calling")]
    public static void AssertNotCalled(PickleContext ctx) {
        Map map = ColonyMap(ctx);
        string? called = CalledPawn(map);

        CosmereLookup.AssertThat(
            ctx,
            called == null,
            "no colonist on the colony map should hear a Bondsmith calling",
            () => $"{called} did; {DescribePlace(ctx, map)}");
    }

    private static string? CalledPawn(Map map) {
        List<Pawn> colonists = map.mapPawns.FreeColonistsSpawned;
        for (int i = 0; i < colonists.Count; i++) {
            List<Hediff> hediffs = colonists[i].health.hediffSet.hediffs;
            for (int h = 0; h < hediffs.Count; h++) {
                if (hediffs[h] is BondsmithCalling calling) return $"{colonists[i].LabelShort} ({calling.sprenName})";
            }
        }

        return null;
    }

    private static string DescribePlace(PickleContext ctx, Map map) {
        return $"the map is on '{WorldUtility.For(map)?.defName ?? "no world"}'; {CosmereLookup.DescribeShards(CosmereLookup.RequireShards(ctx))}";
    }

    private static Map ColonyMap(PickleContext ctx) {
        Map? map = Find.Maps.FirstOrDefault(m => m.IsPlayerHome);
        ctx.Require(map != null, "the save has no colony map; tag the feature with @quickstart:");
        return map!;
    }
}
