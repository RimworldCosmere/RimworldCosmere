using Cosmere.Core.Def;
using Cosmere.Core.ScenarioPart;
using Cosmere.Core.ScenarioPart.Action;
using Cosmere.Core.ShardConnection;
using Cosmere.Pickle.Lookup;
using RimWorks.Pickle;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class CoreWorldSteps {
    [Then("{string} residence toward the shard {string} is above {int}")]
    public static void AssertResidenceAbove(PickleContext ctx, string nickname, string shardName, int bound) {
        int residence = Residence(ctx, nickname, shardName);

        CosmereLookup.AssertThat(
            ctx,
            residence > bound,
            $"'{nickname}' residence toward '{shardName}' should be above {bound}",
            () => $"it is {residence}");
    }

    [Then("{string} residence toward the shard {string} is {int}")]
    public static void AssertResidenceIs(PickleContext ctx, string nickname, string shardName, int expected) {
        int residence = Residence(ctx, nickname, shardName);

        CosmereLookup.AssertThat(
            ctx,
            residence == expected,
            $"'{nickname}' residence toward '{shardName}' should be {expected}",
            () => $"it is {residence}");
    }

    [When("a quest action fires the incident {string}")]
    public static void FireQuestIncident(PickleContext ctx, string incident) {
        GameComponent_ScenarioProgression? progression = Current.Game?.GetComponent<GameComponent_ScenarioProgression>();
        ctx.Require(progression != null, "no game is loaded, so there is no scenario progression to act for");
        ctx.Require(Find.CurrentMap != null, "there is no current map for the incident to fire on");

        new TriggerIncidentAction { incident = incident }.Execute(progression!);
    }

    private static int Residence(PickleContext ctx, string nickname, string shardName) {
        Pawn pawn = CosmereLookup.RequirePawn(ctx, nickname);
        ShardDef shard = CosmereLookup.RequireDef<ShardDef>(shardName);
        ResidenceTracker? tracker = GameComponentCache<ResidenceTracker>.Get();
        ctx.Require(tracker != null, "no game is loaded, so nobody has lived anywhere yet");

        return tracker!.StrengthFor(pawn, shard);
    }
}
