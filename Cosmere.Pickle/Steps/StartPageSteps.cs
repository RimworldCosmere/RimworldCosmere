using System;
using System.Collections.Generic;
using Cosmere.Core.Comp.Game;
using Cosmere.Core.Def;
using Cosmere.Core.UI;
using Cosmere.Pickle.Lookup;
using InterstellarFramework.SystemView;
using RimWorks.Pickle;
using RimWorld;
using Verse;

namespace Cosmere.Pickle.Steps;

[PickleSteps]
public static class StartPageSteps {
    private const string StartPageTypeName = "Cosmere.Core.UI.Page_CosmereStart";

    [Then("the start page is offered for the scenario {string}")]
    public static void AssertOffered(PickleContext ctx, string scenario) {
        List<Page> chain = ChainOf(CosmereLookup.RequireDef<ScenarioDef>(scenario));
        int at = chain.FindIndex(page => page.GetType().FullName == StartPageTypeName);
        Page? following = at >= 0 && at + 1 < chain.Count ? chain[at + 1] : null;

        CosmereLookup.AssertThat(
            ctx,
            following is PageCreateSystem or Page_CreateWorldParams,
            $"the start page should come directly before the Create System page for '{scenario}'",
            () => $"the chain is {Describe(chain)}");
    }

    [Then("the start page is not offered for the scenario {string}")]
    public static void AssertNotOffered(PickleContext ctx, string scenario) {
        List<Page> chain = ChainOf(CosmereLookup.RequireDef<ScenarioDef>(scenario));

        CosmereLookup.AssertThat(
            ctx,
            !chain.Exists(page => page.GetType().FullName == StartPageTypeName),
            $"the start page should not be offered for '{scenario}'",
            () => $"the chain is {Describe(chain)}");
    }

    /// <summary>Opens the start page in the running game, the way a new game opens it.</summary>
    /// <param name="ctx">The scenario's context.</param>
    [When("the start page opens")]
    public static void OpenInGame(PickleContext ctx) {
        CosmereLookup.RequireShards(ctx);
        new Page_CosmereStart().PreOpen();
    }

    /// <summary>Starts a new game on a scenario, opens its start page and remembers the Shards the page lists.</summary>
    /// <param name="ctx">The scenario's context.</param>
    /// <param name="scenario">The ScenarioDef the new game starts with.</param>
    [When("the start page opens for the scenario {string}")]
    public static void OpenForScenario(PickleContext ctx, string scenario) {
        ScenarioDef def = CosmereLookup.RequireDef<ScenarioDef>(scenario);
        Game? before = Current.Game;
        try {
            Current.Game = new Game { InitData = new GameInitData(), Scenario = def.scenario };
            def.scenario.PreConfigure();

            Page? start = null;
            for (Page? page = def.scenario.GetFirstConfigPage(); page != null; page = page.next) {
                if (page is Page_CosmereStart) start = page;
            }

            ctx.Require(start != null, $"the scenario '{scenario}' does not offer the start page");
            start!.PreOpen();

            ListedShards listed = new ListedShards();
            listed.Names.AddRange(Current.Game.GetComponent<Shards>().enabledShards.Keys);
            ctx.Set(listed);
        } finally {
            Current.Game = before;
        }
    }

    /// <summary>Asserts the start page lists a Shard when it opens.</summary>
    /// <param name="ctx">The scenario's context.</param>
    /// <param name="shardName">The ShardDef expected on the page.</param>
    [Then("the start page lists the shard {string}")]
    public static void AssertListed(PickleContext ctx, string shardName) {
        AssertListing(ctx, shardName, true);
    }

    /// <summary>Asserts the start page does not list a Shard when it opens.</summary>
    /// <param name="ctx">The scenario's context.</param>
    /// <param name="shardName">The ShardDef expected off the page.</param>
    [Then("the start page does not list the shard {string}")]
    public static void AssertNotListed(PickleContext ctx, string shardName) {
        AssertListing(ctx, shardName, false);
    }

    private static void AssertListing(PickleContext ctx, string shardName, bool wanted) {
        CosmereLookup.RequireDef<ShardDef>(shardName);
        ListedShards listed;
        try {
            listed = ctx.Get<ListedShards>();
        } catch (InvalidOperationException) {
            ctx.Require(false, "the start page never opened; run 'the start page opens for the scenario' first");
            return;
        }

        CosmereLookup.AssertThat(
            ctx,
            listed.Names.Contains(shardName) == wanted,
            wanted ? $"the start page should list the shard '{shardName}'" : $"the start page should not list the shard '{shardName}'",
            () => $"it lists {(listed.Names.Count == 0 ? "no Shard" : string.Join(", ", listed.Names))}");
    }

    private static List<Page> ChainOf(ScenarioDef scenario) {
        Game? before = Current.Game;
        try {
            Current.Game = new Game { InitData = new GameInitData(), Scenario = scenario.scenario };

            List<Page> chain = [];
            for (Page? page = scenario.scenario.GetFirstConfigPage(); page != null; page = page.next) {
                chain.Add(page);
            }

            return chain;
        } finally {
            Current.Game = before;
        }
    }

    private static string Describe(List<Page> chain) {
        List<string> names = [];
        for (int i = 0; i < chain.Count; i++) {
            names.Add(chain[i].GetType().Name);
        }

        return string.Join(" > ", names);
    }

    private sealed class ListedShards {
        public List<string> Names { get; } = [];
    }
}
