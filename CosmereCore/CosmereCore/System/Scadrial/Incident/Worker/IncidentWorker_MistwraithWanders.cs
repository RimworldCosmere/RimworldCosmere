using Cosmere.System.Scadrial.Comp.Map;
using RimWorld;
using Verse;

namespace Cosmere.System.Scadrial.Incident.Worker;

public class IncidentWorker_MistwraithWanders : IncidentWorker {
    protected override bool CanFireNowSub(IncidentParms parms) {
        return base.CanFireNowSub(parms) && CanArrive(parms, out _);
    }

    protected override bool TryExecuteWorker(IncidentParms parms) {
        if (!CanArrive(parms, out IntVec3 entry)) return false;

        Map map = (Map)parms.target;
        Pawn mistwraith = PawnGenerator.GeneratePawn(PawnKindDefOf.Cosmere_Scadrial_Mistwraith);
        GenSpawn.Spawn(mistwraith, CellFinder.RandomClosewalkCellNear(entry, map, 5), map, Rot4.Random);

        SendStandardLetter(
            def.letterLabel,
            def.letterText,
            def.letterDef ?? LetterDefOf.NeutralEvent,
            parms,
            mistwraith
        );

        return true;
    }

    private bool CanArrive(IncidentParms parms, out IntVec3 entry) {
        entry = IntVec3.Invalid;
        if (parms.target is not Map { IsPlayerHome: true } map) return false;
        if (!MistsWatcher.Enabled(map)) return false;

        MistwraithArrivalConfig config = def.GetModExtension<MistwraithArrivalConfig>();
        if (CountWild(map) >= config.maxWildPerMap) return false;

        return RCellFinder.TryFindRandomPawnEntryCell(out entry, map, CellFinder.EdgeRoadChance_Animal);
    }

    private static int CountWild(Map map) {
        IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
        int count = 0;
        for (int i = 0; i < pawns.Count; i++) {
            if (pawns[i].kindDef == PawnKindDefOf.Cosmere_Scadrial_Mistwraith && pawns[i].Faction == null) count++;
        }

        return count;
    }
}
