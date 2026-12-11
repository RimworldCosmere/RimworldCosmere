using System;
using Cosmere.Core.Settings;
using Verse;

namespace Cosmere.Core.Comp.Thing;

public struct HiddenGeneData : IExposable {
    public GeneDef gene;
    public int interval;

    public void ExposeData() {
        Scribe_Defs.Look(ref gene, "gene");
        Scribe_Values.Look(ref interval, "interval");
    }
}

public class DormantConnection : ThingComp {
    private Dictionary<GeneDef, int> hiddenGenes = [];

    public bool HasDormantConnections => hiddenGenes.Count > 0;

    private Pawn Pawn => (Pawn)parent;

    public override void CompTickInterval(int delta) {
        base.CompTickInterval(delta);

        foreach ((GeneDef? gene, int interval) in hiddenGenes.ToList()) {
            if (!Pawn.IsHashIntervalTick(interval, delta)) continue;
            if (!GetGeneCallback(gene)(Pawn, gene)) continue;

            Pawn.genes.AddGene(gene, true);
            hiddenGenes.Remove(gene);
        }
    }

    private static Func<Pawn, GeneDef, bool> GetGeneCallback(GeneDef gene) {
        if (!gene.HasModExtension<DefModExtension.DormantConnection>()) return (_, _) => false;

        DefModExtension.DormantConnection ext = gene.GetModExtension<DefModExtension.DormantConnection>();
        return ext.Handler is DefModExtension.IDormantConnectionCallback h ? h.Callback : (_, _) => false;
    }

    public void AddHiddenGene(GeneDef geneDef, int interval = 1) {
        // pawn generation can already roll this connection; keep the entry, don't throw on duplicates.
        if (hiddenGenes.ContainsKey(geneDef)) return;

        hiddenGenes.Add(geneDef, interval);
    }

    /// <summary>Drops every hidden gene, so none of them can wake later.</summary>
    public void Clear() {
        hiddenGenes.Clear();
    }

    public override void PostExposeData() {
        base.PostExposeData();

        Scribe_Collections.Look(ref hiddenGenes, "hiddenGenes", LookMode.Def);

        // Null when the save has no such node, which is every save written without Cosmere.
        hiddenGenes ??= [];
    }

    public override string CompInspectStringExtra() {
        if (!Mod.GetModSettings<CoreModSettings>().showDormantConnection || hiddenGenes.Count == 0) {
            return base.CompInspectStringExtra();
        }

        return "CC_PawnHasDormantConnection".Translate(Pawn.Named("PAWN"));
    }
}
