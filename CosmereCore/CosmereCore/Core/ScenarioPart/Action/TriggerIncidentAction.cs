using Cosmere.Core.Def;
using Cosmere.Core.Util;
using RimWorld;
using Verse;

namespace Cosmere.Core.ScenarioPart.Action;

public class TriggerIncidentAction : ProgressionAction {
    public string incident = string.Empty;

    public override void Execute(GameComponent_ScenarioProgression comp) {
        IncidentDef? def = DefDatabase<IncidentDef>.GetNamedSilentFail(incident);
        if (def == null) {
            Log.Warn($"ScenarioProgression: Incident '{incident}' not found");
            return;
        }

        Map? map = Find.CurrentMap;
        if (map == null) return;

        if (!WorldMatches(incident, map)) {
            Log.Warn(
                $"ScenarioProgression: Incident '{incident}' belongs to another world than " +
                $"'{WorldUtility.For(map)?.defName ?? "none"}'; skipping it"
            );
            return;
        }

        IncidentParms parms = StorytellerUtility.DefaultParmsNow(def.category, map);
        def.Worker.TryExecute(parms);
    }

    private static bool WorldMatches(string incidentDefName, Map map) {
        CosmereWorldDef? owner = WorldUtility.WorldForDefName(incidentDefName);
        if (owner == null) return true;

        CosmereWorldDef? here = WorldUtility.For(map);
        if (here == null) return false;

        return WorldGate.Matches(owner.defName, here.defName, here.crossWorld);
    }
}
