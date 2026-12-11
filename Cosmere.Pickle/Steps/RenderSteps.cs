using System;
using System.Text.RegularExpressions;
using Cosmere.Pickle.Lookup;
using RimWorks.Pickle;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class RenderSteps {
    private const float SizeTolerance = 0.01f;

    /// <summary>Spawns a spren of one kind and sex in the player's faction, beside a colonist. The
    /// spren has no bond, so nothing dismisses it between steps.</summary>
    [When("I spawn a {word} {string} spren named {string} beside {string}")]
    public static void SpawnSprenBeside(PickleContext ctx, string sex, string kindDefName, string name, string nickname) {
        Pawn colonist = CosmereLookup.RequirePawn(ctx, nickname);
        ctx.Require(colonist.Spawned, $"'{nickname}' is not on a map, so there is nowhere to put a spren");

        IntVec3 cell = CellFinder.RandomSpawnCellForPawnNear(colonist.Position, colonist.Map, 2);
        SpawnSpren(ctx, kindDefName, ParseSex(ctx, sex), name, cell, colonist.Map);
    }

    [Then("{string} is drawn with texture {string}")]
    public static void AssertDrawnWith(PickleContext ctx, string nickname, string texPath) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);
        List<string> paths = DrawnTexturePaths(pawn);

        CosmereLookup.AssertThat(
            ctx,
            paths.Contains(texPath),
            $"'{nickname}' should be drawn with '{texPath}'",
            () => DescribePaths(paths));
    }

    [Then("{string} is drawn with a texture matching {string}")]
    public static void AssertDrawnMatching(PickleContext ctx, string nickname, string pattern) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);
        List<string> paths = DrawnTexturePaths(pawn);
        Regex regex = new Regex($"^(?:{pattern})$", RegexOptions.None, TimeSpan.FromSeconds(1));

        CosmereLookup.AssertThat(
            ctx,
            paths.Any(regex.IsMatch),
            $"'{nickname}' should be drawn with a texture matching '{pattern}'",
            () => DescribePaths(paths));
    }

    [Then("{string} is not drawn with texture {string}")]
    public static void AssertNotDrawnWith(PickleContext ctx, string nickname, string texPath) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);
        List<string> paths = DrawnTexturePaths(pawn);

        CosmereLookup.AssertThat(
            ctx,
            !paths.Contains(texPath),
            $"'{nickname}' should not be drawn with '{texPath}'",
            () => DescribePaths(paths));
    }

    [Then("{string} draws only the texture {string}")]
    public static void AssertDrawsOnly(PickleContext ctx, string nickname, string texPath) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);
        List<string> paths = DrawnTexturePaths(pawn);

        CosmereLookup.AssertThat(
            ctx,
            paths.Count > 0 && paths.All(p => p == texPath),
            $"'{nickname}' should draw only '{texPath}'",
            () => DescribePaths(paths));
    }

    [Then("{string} is drawn at size {float}")]
    public static void AssertDrawnAtSize(PickleContext ctx, string nickname, float size) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);
        List<PawnGraphicDrawRequest> requests = DrawRequests(pawn);

        ctx.Require(
            pawn.Drawer.renderer.renderTree.TryGetNodeByTag(PawnRenderNodeTagDefOf.Body, out PawnRenderNode? body),
            $"'{nickname}' has no body node in its render tree");

        Mesh? mesh = null;
        for (int i = 0; i < requests.Count; i++) {
            if (requests[i].node == body) mesh = requests[i].mesh;
        }

        ctx.Require(
            mesh != null,
            $"'{nickname}' body node draws nothing right now; {DescribePaths(DrawnTexturePaths(pawn))}");

        float width = MeshPool.GetMetaData(mesh).size.x;
        CosmereLookup.AssertThat(
            ctx,
            Math.Abs(width - size) <= SizeTolerance,
            $"'{nickname}' body should be drawn {size} cells wide",
            () => $"it is drawn {width} cells wide");
    }

    [When("{string} faces {word}")]
    public static void Face(PickleContext ctx, string nickname, string direction) {
        Face(CosmereLookup.RequirePawn(ctx, nickname), ParseDirection(ctx, direction));
    }

    /// <summary>Turns a pawn to a facing and parks it on a long wait so it does not turn back.</summary>
    public static void Face(Pawn pawn, Rot4 facing) {
        pawn.pather?.StopDead();
        pawn.jobs?.StartJob(JobMaker.MakeJob(JobDefOf.Wait, 100000), JobCondition.InterruptForced);
        pawn.Rotation = facing;
    }

    public static Rot4 ParseDirection(PickleContext ctx, string direction) {
        switch (direction.ToLowerInvariant()) {
            case "north": return Rot4.North;
            case "east": return Rot4.East;
            case "south": return Rot4.South;
            case "west": return Rot4.West;
            default:
                ctx.Require(false, $"'{direction}' is not a facing; use north, east, south or west");
                return Rot4.Invalid;
        }
    }

    public static Pawn SpawnSpren(PickleContext ctx, string kindDefName, Gender gender, string name, IntVec3 cell, Map map) {
        PawnKindDef kind = CosmereLookup.RequireDef<PawnKindDef>(kindDefName);
        Pawn spren = PawnGenerator.GeneratePawn(new PawnGenerationRequest(
            kind,
            Faction.OfPlayer,
            forceGenerateNewPawn: true,
            fixedGender: gender,
            forbidAnyTitle: true,
            forceNoGear: true));
        spren.Name = new NameSingle(name);

        GenSpawn.Spawn(spren, cell, map, WipeMode.Vanish);
        ctx.Require(spren.Spawned, $"the {kindDefName} named '{name}' did not spawn at {cell}");
        return spren;
    }

    public static Gender ParseSex(PickleContext ctx, string sex) {
        switch (sex.ToLowerInvariant()) {
            case "female": return Gender.Female;
            case "male": return Gender.Male;
            default:
                ctx.Require(false, $"'{sex}' is not a sex; use female or male");
                return Gender.None;
        }
    }

    /// <summary>The texture path of every node the pawn draws for a standing, south-facing draw.</summary>
    public static List<string> DrawnTexturePaths(Pawn pawn) {
        List<PawnGraphicDrawRequest> requests = DrawRequests(pawn);
        List<string> paths = [];
        for (int i = 0; i < requests.Count; i++) {
            Graphic? graphic = requests[i].node.PrimaryGraphic;
            if (graphic != null) paths.Add(graphic.path);
        }

        return paths;
    }

    private static List<PawnGraphicDrawRequest> DrawRequests(Pawn pawn) {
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
        return requests;
    }

    private static string DescribePaths(List<string> paths) {
        return paths.Count == 0 ? "it draws no textured node" : $"it draws: {string.Join(", ", paths)}";
    }
}
