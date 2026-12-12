using System.Reflection;
using Cosmere.Pickle.Lookup;
using Cosmere.System.Scadrial.Kandra;
using Cosmere.System.Scadrial.Patch.Rendering;
using Cosmere.System.Scadrial.Util;
using RimWorks.Pickle;
using Verse;

namespace Cosmere.Pickle.Steps;

/// <summary>Whether a humanlike is drawn live or from the shared pawn atlas once the camera zooms out.</summary>
[PickleSteps]
public static class AtlasSteps {
    /// <summary>Asserts the pawn is drawn too large for the atlas frame, so it skips the atlas.</summary>
    /// <param name="ctx">The scenario's context.</param>
    /// <param name="nickname">The pawn's short name.</param>
    [Then("{string} skips the pawn atlas")]
    public static void AssertSkipsAtlas(PickleContext ctx, string nickname) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);

        CosmereLookup.AssertThat(
            ctx,
            LargePawnAtlasBypassPatch.DrawsPastAtlasFrame(pawn),
            $"'{nickname}' should skip the pawn atlas",
            () => Describe(pawn));
    }

    /// <summary>Passes for a pawn the atlas frame fits, which the game bakes at 128 pixels per pawn.</summary>
    /// <param name="ctx">The scenario's context.</param>
    /// <param name="nickname">The pawn's short name.</param>
    [Then("{string} uses the pawn atlas")]
    public static void AssertUsesAtlas(PickleContext ctx, string nickname) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);

        CosmereLookup.AssertThat(
            ctx,
            !LargePawnAtlasBypassPatch.DrawsPastAtlasFrame(pawn),
            $"'{nickname}' should use the pawn atlas",
            () => Describe(pawn));
    }

    /// <summary>Reads the pawn's size once, then puts the size cache's stamp ahead of the clock, as a colony started after a longer game finds it.</summary>
    /// <param name="ctx">The scenario's context.</param>
    /// <param name="nickname">The pawn's short name.</param>
    /// <param name="ticks">How far ahead of the game's clock the stamp goes.</param>
    [Given("the koloss size of {string} was last read {int} ticks after the game's clock")]
    public static void StampSizeAhead(PickleContext ctx, string nickname, int ticks) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);
        FieldInfo? stamp = typeof(KolossBulk).GetField("CachedAt", BindingFlags.NonPublic | BindingFlags.Static);
        ctx.Require(stamp != null, "KolossBulk has no CachedAt field left to stamp");

        KolossBulk.For(pawn);
        stamp!.SetValue(null, Find.TickManager.TicksGame + ticks);
    }

    private static string Describe(Pawn pawn) {
        return $"koloss bulk {KolossBulk.For(pawn):0.###}, shown animal "
            + $"'{KandraShapeGraphicUtility.ShownKind(pawn)?.defName ?? "none"}', "
            + $"draw size {KandraShapeGraphicUtility.DrawSizeFor(pawn)}";
    }
}
