using System;
using Cosmere.Pickle.Lookup;
using Cosmere.System.Scadrial.Hemalurgy;
using Cosmere.System.Scadrial.Hemalurgy.Hediff;
using Cosmere.System.Scadrial.Kandra;
using Cosmere.System.Scadrial.Util;
using RimWorks.Pickle;
using RimWorld;
using UnityEngine;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class MistwraithFormSteps {
    private const float SizeTolerance = 0.01f;
    private const int Spacing = 3;
    private const float SearchRadius = 10f;

    /// <summary>Makes a colonist a kandra with a Blessing of Presence and stands it three cells east of another colonist,
    /// so a camera on that colonist frames both.</summary>
    [When("{string} becomes a kandra with hair and its spikes in, beside {string}")]
    public static void BecomeKandra(PickleContext ctx, string nickname, string besideNickname) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);
        Pawn beside = CosmereLookup.RequirePawn(ctx, besideNickname);
        ctx.Require(pawn.Spawned && beside.Spawned, $"'{nickname}' and '{besideNickname}' must both be on a map");

        KandraUtility.Become(pawn, Cosmere.System.Scadrial.HediffDefOf.Cosmere_Scadrial_Hediff_BlessingOfPresence);

        Map map = beside.Map;
        IntVec3 gap = new IntVec3(Spacing, 0, 0);
        IntVec3 spot = IntVec3.Invalid;
        int cells = GenRadial.NumCellsInRadius(SearchRadius);
        for (int i = 0; i < cells; i++) {
            IntVec3 c = beside.Position + GenRadial.RadialPattern[i];
            if (!c.Standable(map) || !(c + gap).InBounds(map) || !(c + gap).Standable(map)) continue;

            spot = c;
            break;
        }

        ctx.Require(spot.IsValid, $"no open ground near '{besideNickname}' to stand the two {Spacing} cells apart");

        Place(beside, spot);
        Place(pawn, spot + gap);
        RenderSteps.Face(pawn, Rot4.South);
        RenderSteps.Face(beside, Rot4.South);
        pawn.Drawer.renderer.SetAllGraphicsDirty();

        CosmereLookup.AssertThat(
            ctx,
            KandraUtility.IsKandra(pawn) && KandraUtility.SpikeCount(pawn) == KandraUtility.SpikesPerBlessing,
            $"'{nickname}' should be a kandra with both spikes of its Blessing in",
            () => $"kandra {KandraUtility.IsKandra(pawn)}, {KandraUtility.SpikeCount(pawn)} spikes");
        CosmereLookup.AssertThat(
            ctx,
            pawn.apparel?.WornApparelCount > 0 && pawn.story?.hairDef != null && pawn.story.hairDef != HairDefOf.Bald,
            $"'{nickname}' should be clothed and have hair, so a mistwraith drawn over it proves both are hidden",
            () => $"{pawn.apparel?.WornApparelCount ?? 0} apparel, hair '{pawn.story?.hairDef?.defName ?? "none"}'");
    }

    [When("all of {string}'s spikes are pulled")]
    public static void PullAllSpikes(PickleContext ctx, string nickname) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);
        PullSpikes(ctx, pawn, KandraUtility.SpikeCount(pawn));
    }

    [When("one of {string}'s spikes is pulled")]
    public static void PullOneSpike(PickleContext ctx, string nickname) {
        PullSpikes(ctx, CosmereLookup.RequirePawn(ctx, nickname), 1);
    }

    [When("{string}'s spikes are restored")]
    public static void RestoreSpikes(PickleContext ctx, string nickname) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);
        KandraUtility.GiveBlessing(pawn, Cosmere.System.Scadrial.HediffDefOf.Cosmere_Scadrial_Hediff_BlessingOfPresence);

        CosmereLookup.AssertThat(
            ctx,
            KandraUtility.SpikeCount(pawn) == KandraUtility.SpikesPerBlessing,
            $"'{nickname}' should have both spikes back",
            () => $"it has {KandraUtility.SpikeCount(pawn)}");
    }

    /// <summary>Measures the one kandra shape node the pawn draws. The vanilla body node is hidden under a shape,
    /// so the shared size step cannot measure this pawn.</summary>
    [Then("the shape drawn over {string}'s spikes is {float} cells wide")]
    public static void AssertShapeWidth(PickleContext ctx, string nickname, float size) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);
        PawnRenderer renderer = pawn.Drawer.renderer;
        renderer.EnsureGraphicsInitialized();

        PawnDrawParms parms = new PawnDrawParms {
            pawn = pawn,
            matrix = Matrix4x4.identity,
            facing = Rot4.South,
            rotDrawMode = renderer.CurRotDrawMode,
            posture = pawn.GetPosture(),
            flags = PawnRenderFlags.Clothes | PawnRenderFlags.Headgear,
            tint = Color.white,
        };

        List<PawnGraphicDrawRequest> requests = [];
        renderer.renderTree.rootNode?.AppendRequests(parms, requests);

        int shapes = 0;
        Mesh? mesh = null;
        for (int i = 0; i < requests.Count; i++) {
            if (requests[i].node is not PawnRenderNode_KandraShape) continue;

            shapes++;
            mesh = requests[i].mesh;
        }

        ctx.Require(shapes == 1, $"'{nickname}' should draw exactly one kandra shape, it draws {shapes}");

        float width = MeshPool.GetMetaData(mesh).size.x;
        CosmereLookup.AssertThat(
            ctx,
            Math.Abs(width - size) <= SizeTolerance,
            $"the shape drawn over '{nickname}' should be {size} cells wide",
            () => $"it is {width} cells wide");
    }

    [Then("{string} can still be operated on, with its spikes pulled")]
    public static void AssertCanBeOperatedOn(PickleContext ctx, string nickname) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);

        CosmereLookup.AssertThat(
            ctx,
            KandraShapeGraphicUtility.WornKind(pawn) == null,
            $"'{nickname}' should keep its operations tab",
            () => $"it wears '{KandraShapeGraphicUtility.WornKind(pawn)?.defName}', which hides the tab");
    }

    private static void Place(Pawn pawn, IntVec3 cell) {
        pawn.pather?.StopDead();
        pawn.Position = cell;
        pawn.Notify_Teleported(endCurrentJob: true, resetTweenedPos: true);
    }

    private static void PullSpikes(PickleContext ctx, Pawn pawn, int count) {
        HemalurgicSpikes? spikes = pawn.health.hediffSet.GetFirstHediffOfDef(
            HemalurgicDefOf.Cosmere_Scadrial_Hediff_HemalurgicSpikes
        ) as HemalurgicSpikes;
        ctx.Require(spikes != null && spikes.SpikeCount >= count, $"'{pawn.LabelShort}' has fewer than {count} spikes to pull");

        for (int i = 0; i < count; i++) spikes!.RemoveSpikeAt(spikes.SpikeCount - 1);

        HemalurgicImplantUtility.UpdateRuinsInfluence(pawn);
        KandraUtility.ReconcileSpikes(pawn);
    }
}
