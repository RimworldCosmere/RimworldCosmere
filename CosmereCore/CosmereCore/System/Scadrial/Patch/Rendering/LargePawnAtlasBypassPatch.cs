using System;
using System.Linq.Expressions;
using System.Reflection;
using Concord;
using Cosmere.System.Scadrial.Kandra;
using Cosmere.System.Scadrial.Util;
using UnityEngine;
using Verse;

namespace Cosmere.System.Scadrial.Patch.Rendering;

/// <summary>Draws a humanlike larger than the pawn atlas frame live at every zoom, so the atlas
/// never crops it when the camera pulls back past zoom 18.</summary>
[Patch]
public abstract class LargePawnAtlasBypassPatch : PawnRenderer {
    private static readonly Func<PawnRenderer, Pawn?>? ReadPawn = BuildPawnReader();

    protected LargePawnAtlasBypassPatch(Pawn pawn) : base(pawn) { }

    /// <summary>Compiles a getter for the private <c>PawnRenderer.pawn</c> field.</summary>
    /// <returns>The getter, or null when the field is gone.</returns>
    public static Func<PawnRenderer, Pawn?>? BuildPawnReader() {
        FieldInfo? field = typeof(PawnRenderer).GetField(
            "pawn",
            BindingFlags.Instance | BindingFlags.NonPublic
        );

        if (field == null) {
            Log.Error(
                "PawnRenderer.pawn not found, so a large pawn cannot be told apart from a colonist here. "
                + "A grown koloss or a kandra wearing a large animal will be cropped past camera zoom 18."
            );
            return null;
        }

        ParameterExpression renderer = Expression.Parameter(typeof(PawnRenderer), "renderer");
        return Expression.Lambda<Func<PawnRenderer, Pawn?>>(Expression.Field(renderer, field), renderer)
            .Compile();
    }

    /// <summary>True for a grown koloss, and for a kandra drawn as an animal wider or taller
    /// than <see cref="KandraShapeEligibility.MaxDrawSize" />.</summary>
    /// <param name="pawn">The pawn being drawn.</param>
    /// <returns>True when the pawn is drawn larger than the pawn atlas frame.</returns>
    public static bool DrawsPastAtlasFrame(Pawn? pawn) {
        if (KolossBulk.For(pawn) > 1f) return true;
        if (KandraShapeGraphicUtility.ShownKind(pawn) == null) return false;

        Vector2 size = KandraShapeGraphicUtility.DrawSizeFor(pawn);
        return size.x > KandraShapeEligibility.MaxDrawSize || size.y > KandraShapeEligibility.MaxDrawSize;
    }

    [Inject("ParallelGetPreRenderResults", 18f, At.Constant)]
    private float SkipAtlasForLargePawn(float minZoom) {
        return DrawsPastAtlasFrame(ReadPawn?.Invoke(this)) ? float.PositiveInfinity : minZoom;
    }
}
