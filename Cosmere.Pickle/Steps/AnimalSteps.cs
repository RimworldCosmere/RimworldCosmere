using System;
using Cosmere.Pickle.Lookup;
using RimWorks.Pickle;
using RimWorld;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class AnimalSteps {
    private const int SpawnRadius = 2;

    [When("I spawn a wild {string} named {string}")]
    public static void SpawnWild(PickleContext ctx, string kindDefName, string name) {
        Pawn animal = SpawnNamed(ctx, kindDefName, name);

        CosmereLookup.AssertThat(
            ctx,
            animal.Faction == null,
            $"the spawned '{name}' should have no faction",
            () => Describe(animal));
    }

    [When("I spawn a tame {string} named {string}")]
    public static void SpawnTame(PickleContext ctx, string kindDefName, string name) {
        Pawn animal = SpawnNamed(ctx, kindDefName, name);
        Tame(ctx, animal);
    }

    [When("I tame {string}")]
    public static void TameNamed(PickleContext ctx, string name) {
        Tame(ctx, RequireAnimal(ctx, name));
    }

    [When("I down the animal {string}")]
    public static void Down(PickleContext ctx, string name) {
        Pawn animal = RequireAnimal(ctx, name);
        HealthUtility.DamageUntilDowned(animal, allowBleedingWounds: false);

        CosmereLookup.AssertThat(
            ctx,
            animal.Downed && !animal.Dead,
            $"'{name}' should be downed and alive",
            () => $"{Describe(animal)} downed={animal.Downed} dead={animal.Dead}");
    }

    [When("I name the wild {string} as {string}")]
    public static void NameWild(PickleContext ctx, string kindDefName, string name) {
        PawnKindDef kind = CosmereLookup.RequireDef<PawnKindDef>(kindDefName);
        Map map = RequireMap(ctx);

        Pawn? unnamed = null;
        int found = 0;
        foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned) {
            if (IsWild(pawn, kind) && pawn.Name == null) {
                unnamed = pawn;
                found++;
            }
        }

        ctx.Require(
            found == 1,
            $"expected exactly one wild '{kindDefName}' with no name, found {found}");

        unnamed!.Name = new NameSingle(name);

        CosmereLookup.AssertThat(
            ctx,
            RequireAnimal(ctx, name) == unnamed,
            $"the wild '{kindDefName}' should answer to '{name}'",
            () => Describe(unnamed));
    }

    [Then("{int} wild {string} are on the map")]
    public static void AssertWildCount(PickleContext ctx, int count, string kindDefName) {
        PawnKindDef kind = CosmereLookup.RequireDef<PawnKindDef>(kindDefName);
        Map map = RequireMap(ctx);

        int wild = 0;
        foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned) {
            if (IsWild(pawn, kind)) {
                wild++;
            }
        }

        CosmereLookup.AssertThat(
            ctx,
            wild == count,
            $"the map should hold {count} wild '{kindDefName}'",
            () => $"it holds {wild}");
    }

    /// <summary>Finds a living animal on the current map by name. Unlike <see cref="CosmereLookup.RequirePawn" />,
    /// it never answers with a colonist who shares the name.</summary>
    /// <param name="ctx">The scenario's context.</param>
    /// <param name="name">The animal's name.</param>
    /// <returns>The spawned animal with that name.</returns>
    public static Pawn RequireAnimal(PickleContext ctx, string name) {
        Map map = RequireMap(ctx);

        foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned) {
            if (pawn.RaceProps.Animal &&
                string.Equals(pawn.Name?.ToStringShort, name, StringComparison.OrdinalIgnoreCase)) {
                return pawn;
            }
        }

        ctx.Require(false, $"no animal named '{name}' on the current map");
        return null!;
    }

    private static Pawn SpawnNamed(PickleContext ctx, string kindDefName, string name) {
        PawnKindDef kind = CosmereLookup.RequireDef<PawnKindDef>(kindDefName);
        Map map = RequireMap(ctx);
        ctx.Require(kind.RaceProps.Animal, $"'{kindDefName}' is not an animal kind");

        float adultAge = kind.RaceProps.lifeStageAges[kind.RaceProps.lifeStageAges.Count - 1].minAge + 1f;
        Pawn animal = PawnGenerator.GeneratePawn(new PawnGenerationRequest(
            kind,
            faction: null,
            fixedBiologicalAge: adultAge,
            fixedChronologicalAge: adultAge));
        animal.Name = new NameSingle(name);

        Pawn? colonist = map.mapPawns.FreeColonistsSpawned.FirstOrDefault();
        IntVec3 anchor = colonist?.Position ?? map.Center;
        GenSpawn.Spawn(animal, CellFinder.RandomClosewalkCellNear(anchor, map, SpawnRadius), map);

        return animal;
    }

    private static void Tame(PickleContext ctx, Pawn animal) {
        ctx.Require(animal.Faction == null, $"'{animal.LabelShort}' already belongs to {animal.Faction}");

        Pawn? handler = animal.Map.mapPawns.FreeColonistsSpawned.FirstOrDefault();
        InteractionWorker_RecruitAttempt.DoRecruit(handler, animal, out _, out _);

        CosmereLookup.AssertThat(
            ctx,
            animal.Faction == Faction.OfPlayer,
            $"'{animal.LabelShort}' should belong to the colony once tamed",
            () => Describe(animal));
    }

    private static bool IsWild(Pawn pawn, PawnKindDef kind) {
        return pawn.kindDef == kind && pawn.Faction == null && !pawn.Dead;
    }

    private static Map RequireMap(PickleContext ctx) {
        Map? map = Find.CurrentMap;
        ctx.Require(map != null, "no current map; tag the feature with @quickstart: or load a save first");
        return map!;
    }

    private static string Describe(Pawn pawn) {
        return $"{pawn.Name?.ToStringShort ?? pawn.LabelShort}: kind={pawn.kindDef.defName} " +
            $"faction={pawn.Faction?.Name ?? "none"} animal={pawn.RaceProps.Animal}";
    }
}
