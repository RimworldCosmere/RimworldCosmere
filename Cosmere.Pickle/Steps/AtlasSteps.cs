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

    private static string Describe(Pawn pawn) {
        return $"koloss bulk {KolossBulk.For(pawn):0.###}, shown animal "
            + $"'{KandraShapeGraphicUtility.ShownKind(pawn)?.defName ?? "none"}', "
            + $"draw size {KandraShapeGraphicUtility.DrawSizeFor(pawn)}";
    }
}
