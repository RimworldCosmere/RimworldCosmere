using System;
using Cosmere.Pickle.Lookup;
using Cosmere.System.Scadrial;
using Cosmere.System.Scadrial.Extension;
using Cosmere.System.Scadrial.Gene;
using Cosmere.System.Scadrial.Hemalurgy;
using Cosmere.System.Scadrial.Hemalurgy.RecipeWorker;
using Cosmere.System.Scadrial.Util;
using RimWorks.Pickle;
using RimWorld;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class MistwraithBlessingSteps {
    private const float AgeToleranceYears = 5f;

    [Then("the Blessing surgeries are not offered on {string}")]
    public static void AssertNoneOffered(PickleContext ctx, string name) {
        Pawn pawn = RequireOnMap(ctx, name);
        List<RecipeDef> recipes = BlessingRecipes(ctx);

        for (int i = 0; i < recipes.Count; i++) {
            string? missing = WhyNotOffered(pawn, recipes[i]);
            CosmereLookup.AssertThat(
                ctx,
                missing != null,
                $"'{recipes[i].defName}' should not be offered on '{name}'",
                () => Describe(pawn));
        }
    }

    [Then("every Blessing surgery is offered on {string}")]
    public static void AssertAllOffered(PickleContext ctx, string name) {
        Pawn pawn = RequireOnMap(ctx, name);
        List<RecipeDef> recipes = BlessingRecipes(ctx);
        ctx.Require(recipes.Count == 4, $"expected 4 Blessing recipes, found {recipes.Count}");

        for (int i = 0; i < recipes.Count; i++) {
            string? missing = WhyNotOffered(pawn, recipes[i]);
            CosmereLookup.AssertThat(
                ctx,
                missing == null,
                $"'{recipes[i].defName}' should be offered on '{name}'",
                () => $"{missing}; {Describe(pawn)}");
        }
    }

    [When("{string} is woken with the Blessing {string}")]
    public static void Wake(PickleContext ctx, string name, string blessingDefName) {
        Pawn animal = AnimalSteps.RequireAnimal(ctx, name);
        HediffDef blessing = CosmereLookup.RequireDef<HediffDef>(blessingDefName);

        Pawn woken = KandraUtility.WakeMistwraith(animal, blessing);
        ctx.Set(new Woken(animal, woken));
    }

    [When("the nameless mistwraith is tamed and woken with the Blessing {string}")]
    public static void TameAndWakeNameless(PickleContext ctx, string blessingDefName) {
        Map? map = Find.CurrentMap;
        ctx.Require(map != null, "no current map");
        HediffDef blessing = CosmereLookup.RequireDef<HediffDef>(blessingDefName);

        Pawn? animal = null;
        int found = 0;
        foreach (Pawn pawn in map!.mapPawns.AllPawnsSpawned) {
            if (pawn.def != Cosmere.System.Scadrial.ThingDefOf.Cosmere_Scadrial_Race_Mistwraith) continue;
            if (pawn.Faction != null || pawn.Name != null) continue;

            animal = pawn;
            found++;
        }

        ctx.Require(found == 1, $"expected exactly one wild mistwraith with no name, found {found}");

        Pawn? handler = map.mapPawns.FreeColonistsSpawned.FirstOrDefault();
        InteractionWorker_RecruitAttempt.DoRecruit(handler, animal!, out _, out _);
        ctx.Require(
            animal!.Name is NameSingle { Numerical: true },
            $"a tamed mistwraith nobody named should have a numbered name, but it is '{animal.Name}'");

        ctx.Set(new Woken(animal, KandraUtility.WakeMistwraith(animal, blessing)));
    }

    [Then("the woken kandra does not have the mistwraith's numbered name")]
    public static void AssertNotNumbered(PickleContext ctx) {
        Woken record = RequireWoken(ctx, "the nameless mistwraith");
        string numbered = record.Animal.Name?.ToStringShort ?? string.Empty;

        CosmereLookup.AssertThat(
            ctx,
            record.Kandra.Name is NameTriple name && name.First != numbered && name.Nick != numbered,
            $"the woken kandra should not be called '{numbered}'",
            () => $"it is called '{record.Kandra.Name?.ToStringFull}'");
    }

    [Then("the player is asked to name the woken kandra")]
    public static void AssertAskedForName(PickleContext ctx) {
        Woken record = RequireWoken(ctx, "the mistwraith");
        bool open = Find.WindowStack.IsOpen<Dialog_NamePawn>();
        int deadline = record.Kandra.babyNamingDeadline;
        Find.WindowStack.TryRemove(typeof(Dialog_NamePawn), false);

        CosmereLookup.AssertThat(
            ctx,
            open && deadline >= Find.TickManager.TicksGame,
            "the naming window should be open, with the whole name still editable",
            () => $"window open={open} naming deadline={deadline} now={Find.TickManager.TicksGame}");
    }

    [Then("the player is not asked to name the woken kandra")]
    public static void AssertNotAskedForName(PickleContext ctx) {
        RequireWoken(ctx, "the mistwraith");
        bool open = Find.WindowStack.IsOpen<Dialog_NamePawn>();
        Find.WindowStack.TryRemove(typeof(Dialog_NamePawn), false);

        ctx.Assert(!open, open ? "the naming window opened for a mistwraith the player had already named" : null);
    }

    [When("{string} is woken as a kandra with the Blessing {string}")]
    public static void MakeKandra(PickleContext ctx, string name, string blessingDefName) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, name);
        KandraUtility.Become(pawn, CosmereLookup.RequireDef<HediffDef>(blessingDefName));

        CosmereLookup.AssertThat(
            ctx,
            KandraUtility.IsKandra(pawn),
            $"'{name}' should be a kandra",
            () => Describe(pawn));
    }

    [When("the Blessing spikes are pulled from {string}")]
    public static void PullSpikes(PickleContext ctx, string name) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, name);
        Hediff? spikes = pawn.health.hediffSet.GetFirstHediffOfDef(
            HemalurgicDefOf.Cosmere_Scadrial_Hediff_HemalurgicSpikes);
        ctx.Require(spikes != null, $"'{name}' carries no spikes to pull");

        pawn.health.RemoveHediff(spikes!);
        KandraUtility.ReconcileSpikes(pawn);
    }

    [When("I move the camera to {string} before it is woken")]
    public static void MoveCameraToAnimal(PickleContext ctx, string name) {
        Pawn animal = AnimalSteps.RequireAnimal(ctx, name);
        Find.CameraDriver.JumpToCurrentMapLoc(animal.Position);
    }

    [Then("the woken {string} left no mistwraith behind")]
    public static void AssertAnimalGone(PickleContext ctx, string name) {
        Woken record = RequireWoken(ctx, name);
        Map map = Find.CurrentMap;

        int mistwraiths = 0;
        foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned) {
            if (IsMistwraithNamed(pawn, name)) mistwraiths++;
        }

        int corpses = 0;
        List<Verse.Thing> lying = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
        for (int i = 0; i < lying.Count; i++) {
            if (lying[i] is Corpse corpse && IsMistwraithNamed(corpse.InnerPawn, name)) corpses++;
        }

        bool inWorld = Find.WorldPawns.Contains(record.Animal);
        CosmereLookup.AssertThat(
            ctx,
            mistwraiths == 0 && corpses == 0 && record.Animal.Discarded && !inWorld,
            $"'{name}' the mistwraith should be gone without a corpse or a world pawn record",
            () => $"mistwraiths={mistwraiths} corpses={corpses} discarded={record.Animal.Discarded} worldPawn={inWorld}");
    }

    [Then("the woken {string} is a kandra colonist")]
    public static void AssertKandraColonist(PickleContext ctx, string name) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, name);

        CosmereLookup.AssertThat(
            ctx,
            pawn == RequireWoken(ctx, name).Kandra && KandraUtility.IsKandra(pawn) && pawn.RaceProps.Humanlike,
            $"'{name}' should be the kandra the mistwraith woke as",
            () => Describe(pawn));
    }

    [Then("the woken {string} carries only the Blessing {string} on {int} spikes")]
    public static void AssertBlessing(PickleContext ctx, string name, string blessingDefName, int spikes) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, name);
        List<Hediff> blessings = KandraUtility.BlessingsOn(pawn);
        int count = KandraUtility.SpikeCount(pawn);

        CosmereLookup.AssertThat(
            ctx,
            blessings.Count == 1 && blessings[0].def.defName == blessingDefName && count == spikes,
            $"'{name}' should carry only '{blessingDefName}' on {spikes} spikes",
            () => Describe(pawn));
    }

    [Then("the woken {string} is generation {int}")]
    public static void AssertGeneration(PickleContext ctx, string name, int generation) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, name);
        KandraHeritage? heritage = pawn.genes?.GetFirstGeneOfType<KandraHeritage>();

        CosmereLookup.AssertThat(
            ctx,
            heritage?.Generation == generation,
            $"'{name}' should be generation {generation}",
            () => Describe(pawn));
    }

    [Then("the woken {string} is about {int} years old")]
    public static void AssertAge(PickleContext ctx, string name, int years) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, name);
        float actual = pawn.ageTracker.AgeChronologicalYearsFloat;

        CosmereLookup.AssertThat(
            ctx,
            Math.Abs(actual - years) <= AgeToleranceYears && pawn.ageTracker.AgeBiologicalYearsFloat <= actual,
            $"'{name}' should be about {years} years old, and no older in body than in years",
            () => Describe(pawn));
    }

    [Then("every skill of the woken {string} is 0")]
    public static void AssertNoSkills(PickleContext ctx, string name) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, name);
        ctx.Require(pawn.skills?.skills != null, $"'{name}' has no skills tracker");

        for (int i = 0; i < pawn.skills!.skills.Count; i++) {
            SkillRecord skill = pawn.skills.skills[i];
            CosmereLookup.AssertThat(
                ctx,
                skill.Level == 0,
                $"'{name}' should have {skill.def.defName} at 0",
                () => $"it is at {skill.Level}");
        }
    }

    [Then("the woken {string} has no Allomancy or Feruchemy gene")]
    public static void AssertNoMetalborn(PickleContext ctx, string name) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, name);
        int allomantic = pawn.genes.GetAllomanticGenes().Count;
        int feruchemic = pawn.genes.GetFeruchemicGenes().Count;

        CosmereLookup.AssertThat(
            ctx,
            allomantic == 0 && feruchemic == 0,
            $"'{name}' should have no Allomancy or Feruchemy gene",
            () => $"allomantic={allomantic} feruchemic={feruchemic}");
    }

    [Then("the woken {string} carries no dormant gene")]
    public static void AssertNoDormantGene(PickleContext ctx, string name) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, name);
        bool dormant = pawn.TryGetComp<Cosmere.Core.Comp.Thing.DormantConnection>()?.HasDormantConnections == true;

        CosmereLookup.AssertThat(
            ctx,
            !dormant,
            $"'{name}' should carry no dormant gene",
            () => "its DormantConnection comp still holds a hidden gene");
    }

    private static bool IsMistwraithNamed(Pawn? pawn, string name) {
        return pawn?.def == Cosmere.System.Scadrial.ThingDefOf.Cosmere_Scadrial_Race_Mistwraith &&
            string.Equals(pawn.Name?.ToStringShort, name, StringComparison.OrdinalIgnoreCase);
    }

    private static string? WhyNotOffered(Pawn pawn, RecipeDef recipe) {
        if (!pawn.def.AllRecipes.Contains(recipe)) return $"{pawn.def.defName} does not list the recipe";
        if (!recipe.AvailableNow) return "the recipe's research is not finished";
        if (!recipe.AvailableOnNow(pawn)) return "the recipe worker refuses the pawn";
        if (!ColonyControls(pawn)) return "the colony does not control the pawn";

        return null;
    }

    private static bool ColonyControls(Pawn pawn) {
        if (pawn.Dead) return false;
        if (pawn.Faction == Faction.OfPlayer) return true;
        if (pawn.IsPrisonerOfColony) return true;
        if (pawn.HostFaction == Faction.OfPlayer && !pawn.health.capacities.CapableOf(PawnCapacityDefOf.Moving)) {
            return true;
        }

        if (pawn.RaceProps.IsFlesh && pawn.Faction != null && pawn.Faction.HostileTo(Faction.OfPlayer)) return false;

        return !pawn.RaceProps.Humanlike && pawn.Downed;
    }

    private static List<RecipeDef> BlessingRecipes(PickleContext ctx) {
        List<RecipeDef> found = [];
        List<RecipeDef> all = DefDatabase<RecipeDef>.AllDefsListForReading;
        for (int i = 0; i < all.Count; i++) {
            if (all[i].workerClass == typeof(GiveBlessing)) found.Add(all[i]);
        }

        ctx.Require(found.Count > 0, "no recipe uses the GiveBlessing worker");
        return found;
    }

    private static Pawn RequireOnMap(PickleContext ctx, string name) {
        Map? map = Find.CurrentMap;
        ctx.Require(map != null, "no current map");

        foreach (Pawn pawn in map!.mapPawns.AllPawnsSpawned) {
            if (string.Equals(pawn.Name?.ToStringShort, name, StringComparison.OrdinalIgnoreCase)) return pawn;
        }

        ctx.Require(false, $"no pawn named '{name}' on the current map");
        return null!;
    }

    private static Woken RequireWoken(PickleContext ctx, string name) {
        Woken? record = ctx.Get<Woken>();
        ctx.Require(record != null, $"'{name}' was never woken in this scenario");
        return record!;
    }

    private static string Describe(Pawn pawn) {
        List<Hediff> blessings = KandraUtility.BlessingsOn(pawn);
        string blessingNames = blessings.Count == 0 ? "none" : string.Join(", ", blessings.Select(b => b.def.defName));

        return $"{pawn.Name?.ToStringShort ?? pawn.LabelShort}: def={pawn.def.defName} " +
            $"faction={pawn.Faction?.Name ?? "none"} kandra={KandraUtility.IsKandra(pawn)} " +
            $"generation={pawn.genes?.GetFirstGeneOfType<KandraHeritage>()?.Generation.ToString() ?? "-"} " +
            $"age={pawn.ageTracker?.AgeChronologicalYearsFloat:F1}/{pawn.ageTracker?.AgeBiologicalYearsFloat:F1} " +
            $"blessings={blessingNames} spikes={KandraUtility.SpikeCount(pawn)} " +
            $"mistwraith={KandraUtility.IsMistwraith(pawn)} downed={pawn.Downed}";
    }

    private sealed record Woken(Pawn Animal, Pawn Kandra);
}
