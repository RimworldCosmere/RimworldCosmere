using System;
using System.Reflection;
using System.Threading.Tasks;
using RimWorks.Pickle;
using RimWorks.Pickle.Autorun;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class QuicktestSteps {
    private const string QuicktestTypeName = "Cosmere.Core.Quickstart.CosmereQuicktest";

    private const float LoadTimeoutSeconds = 175f;

    /// <summary>Runs <c>CosmereQuicktest.Start</c> with its default Shards and waits for the colony map.</summary>
    /// <param name="ctx">The scenario's context.</param>
    /// <returns>A task that completes once the quicktest colony is loaded and faded in.</returns>
    [When("I start the dev quicktest", TimeoutSeconds = 400f)]
    public static async Task StartQuicktest(PickleContext ctx) {
        Type? quicktest = FindQuicktestType();
        ctx.Require(quicktest != null, $"{QuicktestTypeName} is not loaded; Cosmere.Quickstarts is missing");

        object? shards = quicktest!.GetField("DefaultShards", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
        MethodInfo? start = quicktest.GetMethod("Start", BindingFlags.Public | BindingFlags.Static);
        ctx.Require(shards != null && start != null, $"{QuicktestTypeName} has no DefaultShards or Start");

        Game? gameBefore = Current.Game;
        AutorunState.SuppressingFixtureLoad = true;
        try {
            await ctx.WaitUntil(() => !LongEventHandler.AnyEventNowOrWaiting, LoadTimeoutSeconds);

            start!.Invoke(null, [shards]);

            await ctx.WaitUntil(
                () => Current.Game != null
                    && !ReferenceEquals(Current.Game, gameBefore)
                    && Current.ProgramState == ProgramState.Playing
                    && !LongEventHandler.AnyEventNowOrWaiting
                    && Find.CurrentMap != null,
                LoadTimeoutSeconds);
            await ctx.WaitTicks(2);
            await ctx.WaitUntil(() => !ScreenFader.IsFading(), 15f);
        } finally {
            AutorunState.SuppressingFixtureLoad = false;
        }
    }

    private static Type? FindQuicktestType() {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies()) {
            Type? type = assembly.GetType(QuicktestTypeName, false);
            if (type != null) return type;
        }

        return null;
    }
}
