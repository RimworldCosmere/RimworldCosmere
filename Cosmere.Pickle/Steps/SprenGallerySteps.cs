using System;
using Cosmere.Pickle.Lookup;
using Cosmere.System.Roshar.Comp.Thing;
using RimWorks.Pickle;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class SprenGallerySteps {
    private const int MaxSpawns = 30;

    /// <summary>Lines up one spren per art set of a kind in a row beside a colonist, named
    /// <c>&lt;Kind&gt; 1</c> onward in texture path order. Unbonded spren from earlier steps are removed first.</summary>
    [When("I set up a gallery of {int} {string} sets beside {string}")]
    public static void SetUpGallery(PickleContext ctx, int sets, string kindDefName, string nickname) {
        Pawn colonist = CosmereLookup.RequirePawn(ctx, nickname);
        ctx.Require(colonist.Spawned, $"'{nickname}' is not on a map, so there is nowhere to put a gallery");
        PawnKindDef kind = CosmereLookup.RequireDef<PawnKindDef>(kindDefName);
        Map map = colonist.Map;

        ClearUnbondedSpren(map);

        IntVec3 start = FindRow(ctx, colonist, sets + 1);
        Teleport(colonist, start);

        string placeholder = kind.lifeStages[0].bodyGraphicData.texPath;
        string kindName = kindDefName.Substring(kindDefName.LastIndexOf('_') + 1);
        SortedDictionary<string, Pawn> bySet = new SortedDictionary<string, Pawn>(StringComparer.Ordinal);
        IntVec3 spawnCell = start + IntVec3.East;

        for (int attempt = 0; attempt < MaxSpawns && bySet.Count < sets; attempt++) {
            Gender gender = attempt % 2 == 0 ? Gender.Female : Gender.Male;
            Pawn spren = RenderSteps.SpawnSpren(ctx, kindDefName, gender, $"{kindName} gallery {attempt}", spawnCell, map);
            string? path = BodyPath(spren);

            if (path == null || path == placeholder || bySet.ContainsKey(path)) {
                spren.Destroy(DestroyMode.Vanish);
                Find.UniqueIDsManager.GetNextThingID();
                continue;
            }

            bySet[path] = spren;
            spawnCell += IntVec3.East;
        }

        CosmereLookup.AssertThat(
            ctx,
            bySet.Count == sets,
            $"the {kindName} gallery should show {sets} sets within {MaxSpawns} spawns",
            () => $"it found {bySet.Count}: {string.Join(", ", bySet.Keys)}");

        Pawn[] gallery = [.. bySet.Values];
        for (int i = 0; i < gallery.Length; i++) {
            gallery[i].Name = new NameSingle($"{kindName} {i + 1}");
            Teleport(gallery[i], start + IntVec3.East * (i + 1));
        }

        ctx.Set(gallery);
    }

    [When("every spren in the gallery faces {word}")]
    public static void GalleryFaces(PickleContext ctx, string direction) {
        Rot4 facing = RenderSteps.ParseDirection(ctx, direction);
        Pawn[] gallery = ctx.Get<Pawn[]>();
        for (int i = 0; i < gallery.Length; i++) {
            RenderSteps.Face(gallery[i], facing);
        }
    }

    private static string? BodyPath(Pawn spren) {
        List<string> paths = RenderSteps.DrawnTexturePaths(spren);
        return paths.Count == 0 ? null : paths[0];
    }

    private static void ClearUnbondedSpren(Map map) {
        List<Pawn> pawns = [.. map.mapPawns.AllPawnsSpawned];
        for (int i = 0; i < pawns.Count; i++) {
            SprenBond? bond = pawns[i].TryGetComp<SprenBond>();
            if (bond != null && bond.BondedRadiant == null) pawns[i].Destroy(DestroyMode.Vanish);
        }
    }

    private static IntVec3 FindRow(PickleContext ctx, Pawn colonist, int length) {
        Map map = colonist.Map;
        foreach (IntVec3 start in GenRadial.RadialCellsAround(colonist.Position, 25f, true)) {
            if (RowIsClear(map, start, length, colonist)) return start;
        }

        ctx.Require(false, $"no clear row of {length} cells within 25 of '{colonist.LabelShort}'");
        return IntVec3.Invalid;
    }

    private static bool RowIsClear(Map map, IntVec3 start, int length, Pawn colonist) {
        for (int i = 0; i < length; i++) {
            IntVec3 cell = start + IntVec3.East * i;
            if (!cell.InBounds(map) || !cell.Standable(map) || cell.Fogged(map) || cell.Roofed(map)) return false;
        }

        for (int x = -1; x <= length; x++) {
            for (int z = -1; z <= 1; z++) {
                IntVec3 cell = start + new IntVec3(x, 0, z);
                if (!cell.InBounds(map)) continue;

                Pawn? occupant = cell.GetFirstPawn(map);
                if (occupant != null && occupant != colonist) return false;
            }
        }

        return true;
    }

    private static void Teleport(Pawn pawn, IntVec3 cell) {
        pawn.pather?.StopDead();
        pawn.Position = cell;
        pawn.Notify_Teleported();
    }
}
