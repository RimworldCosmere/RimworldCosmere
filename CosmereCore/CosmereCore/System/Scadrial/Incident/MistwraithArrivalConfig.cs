namespace Cosmere.System.Scadrial.Incident;

/// <summary>How often a wild mistwraith follows the mists in, and how many one map can hold.</summary>
public class MistwraithArrivalConfig : Verse.DefModExtension {
    /// <summary>The chance, from 0 to 1, that a mistwraith arrives on a night the mists come.</summary>
    public float chancePerNight = 0.125f;

    /// <summary>The most wild mistwraiths one map holds. A tamed one does not count.</summary>
    public int maxWildPerMap = 1;
}
