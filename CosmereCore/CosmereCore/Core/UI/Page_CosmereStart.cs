using System.Collections.Generic;
using Cosmere.Core.Def;
using Cosmere.Core.UI.Dock;
using Cosmere.Core.Util;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Cosmere.Core.UI;

/// <summary>
///     The new-game page where the player picks the game's Shards and the features of the
///     unnamed planet, before the star system is built.
/// </summary>
public class Page_CosmereStart : Page {
    private const float Unit = 16f;
    private const float ColumnWidth = 640f;
    private const float RowHeight = Unit * 4f;
    private const float ButtonWidth = 150f;
    private const float ValueWidth = 220f;

    private static readonly Color LabelColor = new Color(0.86f, 0.79f, 0.62f);
    private static readonly Color DividerColor = new Color(1f, 1f, 1f, 0.12f);
    private static readonly Color ValueColor = new Color(1f, 1f, 1f);

    /// <inheritdoc />
    public override string PageTitle => "CC_StartPage_Title".Translate();

    /// <summary>Enables the default Shards of the start planet's world, so the page shows them when it opens.</summary>
    public override void PreOpen() {
        base.PreOpen();
        ShardUtility.Shards?.EnableDefaultShards(WorldUtility.ForStartPlanet(), ScenarioDefUtility.CurrentEra);
    }

    /// <inheritdoc />
    public override void DoWindowContents(Rect inRect) {
        DrawPageTitle(inRect);
        Rect main = GetMainRect(inRect);
        Rect column = new Rect(main.x, main.y, Mathf.Min(ColumnWidth, main.width), main.height);

        string blurb = "CC_StartPage_Blurb".Translate();
        float blurbHeight;
        using (new TextBlock(GameFont.Small, TextAnchor.UpperLeft, ColoredText.SubtleGrayColor)) {
            blurbHeight = Text.CalcHeight(blurb, column.width);
            Widgets.Label(column.TopPartPixels(blurbHeight), blurb);
        }

        Rect panel = new Rect(column.x, column.y + blurbHeight + Unit, column.width, RowHeight * 2f);
        ParchmentTex.DrawField(panel);

        Rect shardsRow = panel.TopPartPixels(RowHeight);
        Rect featuresRow = panel.BottomPartPixels(RowHeight);

        if (DrawRow(shardsRow, "CC_World_ShardsLabel".Translate(), "CC_StartPage_ShardsDesc".Translate(), EnabledShards())) {
            Find.WindowStack.Add(new Dialog_SelectShards(DefDatabase<ShardDef>.AllDefsListForReading));
        }

        using (new TextBlock(DividerColor)) {
            Widgets.DrawLineHorizontal(panel.x + Unit, featuresRow.y, panel.width - Unit * 2f);
        }

        if (DrawRow(featuresRow, "CC_World_FeaturesLabel".Translate(), "CC_StartPage_FeaturesDesc".Translate(), ChosenFeatures())) {
            Find.WindowStack.Add(new Dialog_CosmereFeatures());
        }

        DoBottomButtons(inRect);
    }

    private static bool DrawRow(Rect row, string label, string description, string value) {
        Widgets.DrawHighlightIfMouseover(row);
        MouseoverSounds.DoRegion(row);
        TooltipHandler.TipRegion(row, value);

        Rect inner = row.ContractedBy(Unit, Unit * 0.5f);
        Rect button = new Rect(inner.xMax - ButtonWidth, inner.center.y - BottomButSize.y * 0.5f, ButtonWidth, BottomButSize.y);
        Rect valueRect = new Rect(button.x - Unit - ValueWidth, inner.y, ValueWidth, inner.height);
        Rect text = new Rect(inner.x, inner.y, valueRect.x - Unit - inner.x, inner.height);

        using (new TextBlock(GameFont.Small, TextAnchor.LowerLeft, LabelColor)) {
            Widgets.Label(text.TopHalf(), label);
        }

        using (new TextBlock(GameFont.Tiny, TextAnchor.UpperLeft, ColoredText.SubtleGrayColor)) {
            Widgets.Label(text.BottomHalf(), description.Truncate(text.width));
        }

        using (new TextBlock(GameFont.Small, TextAnchor.MiddleRight, ValueColor)) {
            Widgets.Label(valueRect, value.Truncate(valueRect.width));
        }

        bool clicked = Widgets.ButtonText(button, "CC_World_Edit".Translate(), doMouseoverSound: false);
        clicked |= Widgets.ButtonInvisible(row);
        return clicked;
    }

    private static string EnabledShards() {
        List<string> names = [];
        List<ShardDef> shards = DefDatabase<ShardDef>.AllDefsListForReading;
        for (int i = 0; i < shards.Count; i++) {
            if (ShardUtility.IsEnabled(shards[i])) names.Add(shards[i].LabelCap);
        }

        return names.Count == 0 ? "CC_World_NoShards".Translate().Resolve() : string.Join(", ", names);
    }

    private static string ChosenFeatures() {
        List<CosmereFeatureDef> features = FeatureUtility.All;
        int chosen = 0;
        for (int i = 0; i < features.Count; i++) {
            if (FeatureUtility.IsChosen(features[i])) chosen++;
        }

        return "CC_Features_TabTip".Translate(chosen.Named("ON"), features.Count.Named("TOTAL")).Resolve();
    }
}
