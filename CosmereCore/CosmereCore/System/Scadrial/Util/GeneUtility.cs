using Cosmere.Core.Def;
using Cosmere.Core.Util;
using Cosmere.System.Scadrial.Def;
using RimWorld;
using UnityEngine;
using Verse;

namespace Cosmere.System.Scadrial.Util;

public static class GeneUtility {
    private static bool IsHarmony => ShardUtility.AreAnyEnabled(ShardDefOf.Harmony);

    private static bool IsRuin => ShardUtility.AreAnyEnabled(ShardDefOf.Ruin);

    private static bool IsPreservation => ShardUtility.AreAnyEnabled(ShardDefOf.Preservation);

    /// <summary>
    ///     Genes are assigned before the pawn is named, so a fresh generation has none yet - only a
    ///     pawn being redressed already has a name to read.
    /// </summary>
    private static string GenerationLabel(Pawn pawn) {
        return pawn.Name?.ToStringShort ?? pawn.kindDef?.defName ?? "unnamed";
    }

    /// <summary>Whether a pawn born to the world may roll for Allomancy and Feruchemy. The enabled Shards decide the roll itself.</summary>
    public static bool BirthRollOn(CosmereWorldDef? world) {
        return WorldUtility.IsActiveOn(WorldDefOf.Scadrial, world);
    }

    /// <summary>Gives a humanlike its Scadrian heritage, then the birth roll when <see cref="BirthRollOn" /> allows it.</summary>
    public static void AssignScadrialGenes(Pawn pawn, CosmereWorldDef? world) {
        if (pawn.genes == null || !pawn.RaceProps.Humanlike) {
            return;
        }

        Pawn_GeneTracker genes = pawn.genes;
        if (genes.Xenotype?.Equals(XenotypeDefOf.Cosmere_Scadrial_Xenotype_Skaa) ?? false) {
            AddHeritageGene(genes, GeneDefOf.Cosmere_Scadrial_Gene_TerrisHeritage, 0.10f);
            AddHeritageGene(genes, GeneDefOf.Cosmere_Scadrial_Gene_NobleHeritage, 0.10f);
        }

        if (genes.Xenotype?.Equals(XenotypeDefOf.Cosmere_Scadrial_Xenotype_Noble) ?? false) {
            AddHeritageGene(genes, GeneDefOf.Cosmere_Scadrial_Gene_TerrisHeritage, 0.10f);
        }

        if (!BirthRollOn(world)) return;

        bool isTerris = IsTerris(pawn);
        bool isNoble = IsNoble(pawn);
        bool isMetalbornBlocked = IsMetalbornBlocked(pawn);

        if (isMetalbornBlocked) {
            return;
        }

        if (IsPreservation) {
            AssignPreservationGenes(pawn, isNoble, isTerris);
            return;
        }

        // Harmony system: no nobles, no block, no mistborn/full feruchemists
        if (IsHarmony) AssignHarmonyGenes(pawn, isTerris);
    }

    /// <summary>Preservation and Ruin, the pre-Catacendre split: nobles roll Allomancy, Terris Feruchemy.</summary>
    private static void AssignPreservationGenes(Pawn pawn, bool isNoble, bool isTerris) {
        float preservation = ConnectionFactor(pawn, ShardDefOf.Preservation);
        if (isNoble) RollAllomanticLineage(pawn, preservation);

        // Ruin logic
        if (!IsRuin) return;
        if (!isTerris) return;

        RollFeruchemicLineage(pawn);
    }

    private static void RollAllomanticLineage(Pawn pawn, float preservation) {
        bool success = RollChance(Eased(128, preservation), out string roll);
        Log.Debug(
            $"Trying for Mistborn. Pawn={GenerationLabel(pawn)} Success={success} Roll={roll}"
        );
        if (success) {
            AddMistborn(pawn);
            return;
        }

        success = RollChance(Eased(16, preservation), out roll);
        Log.Debug(
            $"Trying for Misting. Pawn={GenerationLabel(pawn)} Success={success} Roll={roll}"
        );
        if (success) AddRandomAllomanticGene(pawn);
    }

    // Full Feruchemists were far more common than Ferrings among Terris - most were Full, or nothing.
    private static void RollFeruchemicLineage(Pawn pawn) {
        bool success = RollChance(16, out string roll);
        Log.Debug(
            $"Trying for full feruchemist. Pawn={GenerationLabel(pawn)} Success={success} Roll={roll}"
        );
        if (success) {
            AddFullFeruchemist(pawn);
            return;
        }

        success = RollChance(64, out roll);
        Log.Debug(
            $"Trying for Ferring. Pawn={GenerationLabel(pawn)} Success={success} Roll={roll}"
        );
        if (success) AddRandomFeruchemicalGene(pawn);
    }

    private static void AssignHarmonyGenes(Pawn pawn, bool isTerris) {
        bool success = RollChance(Eased(16, ConnectionFactor(pawn, ShardDefOf.Harmony)), out string roll);
        Log.Debug(
            $"Trying for random misting. Pawn={GenerationLabel(pawn)} Success={success} Roll={roll}"
        );
        if (success) {
            AddRandomAllomanticGene(pawn);
        }

        if (!isTerris) return;

        success = RollChance(16, out roll);
        Log.Debug(
            $"Trying for random ferring. Pawn={GenerationLabel(pawn)} Success={success} Roll={roll}"
        );
        if (success) AddRandomFeruchemicalGene(pawn);
    }

    public static void EnforceSkaaPurityInheritance(Pawn generated, Pawn other, PawnGenerationRequest request) {
        // Only applies to humanlike pawns
        if (!generated.RaceProps.Humanlike || generated.genes == null) return;

        // Identify both parents
        Pawn? parent1 = request.FixedLastName != null ? generated.GetFather() : other;
        Pawn? parent2 = request.FixedLastName != null ? other : generated.GetMother();

        if (parent1 == null || parent2 == null) return;

        GeneDef skaaPurity = GeneDefOf.Cosmere_Scadrial_Gene_SkaaPurity;
        bool parent1Skaa =
            parent1.genes?.HasActiveGene(skaaPurity) == true;
        bool parent2Skaa =
            parent2.genes?.HasActiveGene(skaaPurity) == true;
        bool childSkaa = generated.genes.HasActiveGene(skaaPurity);

        // Remove if child inherited it but only one parent had it
        if (!childSkaa || parent1Skaa && parent2Skaa) return;
        generated.genes.RemoveGene(skaaPurity);
        Log.Debug(
            $"Removed {skaaPurity.defName} from {generated.NameFullColored} (only one parent had it)"
        );
    }

    public static void AddRandomAllomanticGene(Pawn pawn, bool canSnap = true, bool snapped = false) {
        List<MetallicArtsMetalDef> allDefs = DefDatabase<MetallicArtsMetalDef>.AllDefsListForReading;
        List<MetallicArtsMetalDef> candidates = [];
        for (int i = 0; i < allDefs.Count; i++) {
            // God metals are never rolled - swallowing atium, lerasium or leratium makes an atium Misting, not birth.
            if (allDefs[i].godMetal) continue;
            if (allDefs[i].allomancy != null) candidates.Add(allDefs[i]);
        }

        if (candidates.Count == 0) return;
        MetallicArtsMetalDef metal = candidates.RandomElement();
        AddGene(pawn, GeneDefOf.GetMistingGeneForMetal(metal), canSnap, snapped);
    }

    public static void AddRandomFeruchemicalGene(Pawn pawn, bool canSnap = true, bool snapped = false) {
        List<MetallicArtsMetalDef> allDefs = DefDatabase<MetallicArtsMetalDef>.AllDefsListForReading;
        List<MetallicArtsMetalDef> candidates = [];
        for (int i = 0; i < allDefs.Count; i++) {
            // Same as Allomancy: an atium Ferring is made, never born.
            if (allDefs[i].godMetal) continue;
            if (allDefs[i].feruchemy != null) candidates.Add(allDefs[i]);
        }

        if (candidates.Count == 0) return;
        MetallicArtsMetalDef metal = candidates.RandomElement();
        AddGene(pawn, GeneDefOf.GetFerringGeneForMetal(metal), canSnap, snapped);
    }

    public static void AddGene(Pawn pawn, GeneDef? gene, bool canSnap = true, bool snapped = false) {
        if (gene == null) return;
        if (pawn.genes.HasActiveGene(gene)) return;

        if (!pawn.TryGetComp(out Core.Comp.Thing.DormantConnection dormantConnection)) snapped = true;
        if (snapped) {
            SnapUtility.Snap(pawn);
        } else if (canSnap && Rand.Chance(1f / 16f)) {
            SnapUtility.Snap(pawn);
            snapped = true;
        }

        if (snapped) {
            pawn.genes.EnsureGene(gene);
        } else {
            dormantConnection.AddHiddenGene(gene);
        }
    }

    public static void AddMistborn(Pawn pawn, bool canSnap = true, bool snapped = false, string? snapCause = null) {
        if (snapped) {
            SnapUtility.Snap(pawn, snapCause);
        } else if (canSnap && Rand.Chance(1f / 16f)) {
            SnapUtility.Snap(pawn, snapCause);
            snapped = true;
        }

        List<MetallicArtsMetalDef> allDefs = DefDatabase<MetallicArtsMetalDef>.AllDefsListForReading;
        for (int i = 0; i < allDefs.Count; i++) {
            if (allDefs[i].allomancy?.userName != null) {
                AddGene(pawn, GeneDefOf.GetMistingGeneForMetal(allDefs[i]), false, snapped);
            }
        }

        pawn.story.EnsureTrait(TraitDefOf.Cosmere_Scadrial_Trait_Mistborn);
    }

    public static void AddFullFeruchemist(
        Pawn pawn,
        bool canSnap = true,
        bool snapped = false,
        string? snapCause = null
    ) {
        if (snapped) {
            SnapUtility.Snap(pawn, snapCause);
        } else if (canSnap && Rand.Chance(1f / 16f)) {
            SnapUtility.Snap(pawn, snapCause);
            snapped = true;
        }

        List<MetallicArtsMetalDef> allDefs = DefDatabase<MetallicArtsMetalDef>.AllDefsListForReading;
        for (int i = 0; i < allDefs.Count; i++) {
            if (allDefs[i].feruchemy != null) {
                AddGene(pawn, GeneDefOf.GetFerringGeneForMetal(allDefs[i]), false, snapped);
            }
        }

        pawn.story.EnsureTrait(TraitDefOf.Cosmere_Scadrial_Trait_FullFeruchemist);
    }

    private static bool IsTerris(Pawn pawn) {
        return pawn.genes?.HasActiveGene(GeneDefOf.Cosmere_Scadrial_Gene_TerrisHeritage) == true;
    }

    private static bool IsNoble(Pawn pawn) {
        return pawn.genes?.HasActiveGene(GeneDefOf.Cosmere_Scadrial_Gene_NobleHeritage) == true;
    }

    private static bool IsMetalbornBlocked(Pawn pawn) {
        return !IsHarmony && pawn.genes?.HasActiveGene(GeneDefOf.Cosmere_Scadrial_Gene_SkaaPurity) == true;
    }

    /// <summary>
    ///     The colony's tie to a Shard, or 1.0 for anyone who is not the player's. Raiders and
    ///     world pawns generate through the same path, and a colony boon should not be handing
    ///     the Final Empire more Mistings.
    /// </summary>
    private static float ConnectionFactor(Pawn pawn, Core.Def.ShardDef shard) {
        if (pawn.Faction?.IsPlayer != true) return 1f;
        return Current.Game?.GetComponent<Core.Comp.Game.ShardConnections>()?.Get(shard) ?? 1f;
    }

    /// <summary>Shortens a one-in-N roll by the connection factor. Never below one-in-one.</summary>
    private static int Eased(int oneIn, float factor) {
        return factor <= 1f ? oneIn : Mathf.Max(1, Mathf.RoundToInt(oneIn / factor));
    }

    private static bool RollChance(int oneIn, out string rollString) {
        int roll = Rand.RangeInclusive(1, oneIn);
        rollString = $"{roll}/{oneIn}";

        return roll == 1;
    }

    private static void AddHeritageGene(Pawn_GeneTracker genes, GeneDef def, float chance) {
        if (Rand.Chance(chance) && !genes.HasActiveGene(def)) {
            genes.AddGene(def, false);
        }
    }
}
