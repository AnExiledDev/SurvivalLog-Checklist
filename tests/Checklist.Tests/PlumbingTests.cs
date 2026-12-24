using Checklist.Core;
using Jint;
using Xunit;

namespace Checklist.Tests;

/// <summary>The small parts between the plugin and the page: messages in, calls out, and which guide is current.</summary>
public class PlumbingTests
{
    [Theory]
    [InlineData("slmod|checklist|need|0|1", 0, 1)]
    [InlineData("slmod|checklist|need|6|42", 6, 42)]
    [InlineData("slmod|checklist|need|8|1", 8, 1)]
    public void A_need_message_names_its_tab_and_the_guide_it_is_for(string message, int tab, int stamp)
    {
        Assert.Equal(new PageCommand.Need(tab, stamp), PageCommand.Parse(message));
    }

    [Theory]
    [InlineData("slmod|checklist|need|9|1")]
    [InlineData("slmod|checklist|need|-1|1")]
    [InlineData("slmod|checklist|need|1")]
    [InlineData("slmod|checklist|need|a|1")]
    [InlineData("slmod|checklist|open|1")]
    [InlineData("slmod|other|need|0|1")]
    [InlineData(null)]
    public void Anything_else_is_unknown(string? message)
    {
        Assert.IsType<PageCommand.Unknown>(PageCommand.Parse(message));
    }

    [Fact]
    public void A_fresh_install_shows_names_icons_and_how_to_get_it()
    {
        Assert.True(Settings.Default.ShowNames);
        Assert.True(Settings.Default.ShowIcons);
        Assert.True(Settings.Default.ShowHowTo);
    }

    [Fact]
    public void The_page_saying_it_has_no_script_is_its_own_message()
    {
        Assert.IsType<PageCommand.NoScript>(PageCommand.Parse("slmod|checklist|noscript"));
    }

    [Fact]
    public void The_page_says_when_the_codex_opens()
    {
        Assert.IsType<PageCommand.Opened>(PageCommand.Parse("slmod|checklist|open"));
    }

    [Fact]
    public void Setup_carries_every_setting_the_stamp_and_the_title_in_the_games_language()
    {
        Assert.Equal("setup({names:true,icons:false,howto:true,stamp:3,title:\"How to get it\",link:\"Open in Field Guide\"})", PageCalls.Setup(new Settings(true, false, true), false, 3));
        Assert.Contains("title:\"" + Words.Title.Zh + "\"", PageCalls.Setup(new Settings(false, true, false), true, 0));
    }

    [Fact]
    public void A_tabs_lines_reach_the_page_as_they_were_written_whatever_characters_they_hold()
    {
        var entries = new Dictionary<int, IReadOnlyList<string>>
        {
            [2101] = new[] { "Buy \"it\"", "a\\b</script>\nnext" },
            [7] = Array.Empty<string>(),
        };
        var engine = new Engine();

        var names = new Dictionary<int, string> { [2101] = "Rice \"cake\"</script>" };

        engine.Execute("var got; function lines(tab, stamp, entries, names) { got = { tab: tab, stamp: stamp, entries: entries, names: names }; }");
        engine.Execute(PageCalls.Lines(4, 9, entries, names));

        Assert.Equal(4, (int)engine.Evaluate("got.tab").AsNumber());
        Assert.Equal(9, (int)engine.Evaluate("got.stamp").AsNumber());
        Assert.Equal("Buy \"it\"", engine.Evaluate("got.entries['2101'][0]").AsString());
        Assert.Equal("a\\b</script>\nnext", engine.Evaluate("got.entries['2101'][1]").AsString());
        Assert.Equal(0, (int)engine.Evaluate("got.entries['7'].length").AsNumber());
        Assert.Equal("Rice \"cake\"</script>", engine.Evaluate("got.names['2101']").AsString());
    }

    [Fact]
    public void A_tab_asked_for_while_the_guide_is_being_built_is_sent_once_it_is_ready()
    {
        var state = new GuideState();
        var stamp = state.Begin();

        Assert.Null(state.Ask(2, stamp));
        Assert.Null(state.TakeWaiting());
        Assert.True(state.Finish(stamp, Calls("a")));
        Assert.Equal("a2", state.TakeWaiting());
        Assert.Null(state.TakeWaiting());
        Assert.Equal("a5", state.Ask(5, stamp));
        Assert.Null(state.TakeWaiting());
    }

    [Fact]
    public void A_request_for_an_older_guide_gets_nothing_and_is_not_kept()
    {
        var state = new GuideState();
        var old = state.Begin();

        state.Finish(old, Calls("old"));

        var current = state.Begin();

        Assert.False(state.IsReady);
        Assert.Null(state.Ask(1, old));
        Assert.True(state.Finish(current, Calls("new")));
        Assert.Null(state.TakeWaiting());
        Assert.Equal("new1", state.Ask(1, current));
    }

    [Fact]
    public void A_build_that_finishes_after_a_newer_one_started_is_thrown_away()
    {
        var state = new GuideState();
        var old = state.Begin();

        state.Ask(0, old);

        var current = state.Begin();

        Assert.False(state.Finish(old, Calls("old")));
        Assert.False(state.IsReady);
        Assert.True(state.Finish(current, Calls("new")));
        Assert.Null(state.TakeWaiting());
    }

    [Fact]
    public void Nothing_is_on_until_a_setting_is()
    {
        Assert.False(default(Settings).IsAnyOn);
        Assert.True(new Settings(false, false, true).IsAnyOn);
        Assert.True(new Settings(false, true, false).IsAnyOn);
        Assert.True(new Settings(true, false, false).IsAnyOn);
    }

    [Theory]
    [InlineData("Production", "305;337", false, new[] { 305, 337 })]
    [InlineData("Cooking", "2007", true, new[] { 2007 })]
    [InlineData("production", " 305 ; x ; 0 ;337", false, new[] { 305, 337 })]
    public void A_card_reads_which_recipes_it_unlocks_and_of_which_kind(string kind, string recipes, bool isCooking, int[] ids)
    {
        var card = CardUnlock.Read("Large Item Storage", kind, recipes);

        Assert.NotNull(card);
        Assert.Equal(isCooking, card!.IsCooking);
        Assert.Equal(ids, card.Recipes);
    }

    [Theory]
    [InlineData("Brewing", "5")]
    [InlineData("Production", "")]
    [InlineData("Production", null)]
    [InlineData(null, "5")]
    public void A_card_that_unlocks_nothing_the_guide_knows_is_skipped(string? kind, string? recipes)
    {
        Assert.Null(CardUnlock.Read("Card", kind, recipes));
    }

    [Fact]
    public void A_card_with_no_name_is_skipped()
    {
        Assert.Null(CardUnlock.Read(" ", "Production", "5"));
    }

    /// <summary>
    /// The table copy runs over many frames while other mods can still add rows, so it waits for the game's last load
    /// step and walks a copy of each table's rows, never the table itself. The adapter is not built into the tests, so
    /// this reads its source.
    /// </summary>
    [Fact]
    public void The_table_copy_waits_for_the_load_to_finish_and_never_walks_a_live_table()
    {
        var source = AdapterSource("TableCopy.cs");

        if (source == null) return;

        Assert.Contains("config._towerWaveRewardTiers is not null", source);
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(source, @"\.Values\b"));
        Assert.Contains("foreach (var row in table.Values) rows.Add(row);", source);
    }

    private static string? AdapterSource(string file)
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            var path = Path.Combine(dir.FullName, "src", "Checklist", "Adapters", file);

            if (File.Exists(path)) return File.ReadAllText(path);
        }

        return null;
    }

    private static string[] Calls(string prefix) => Enumerable.Range(0, Guide.TabCount).Select(tab => prefix + tab).ToArray();
}
