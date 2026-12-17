using Checklist.Core;
using Xunit;

namespace Checklist.Tests;

/// <summary>
/// The guide built from the real tables of the game build the mods compile against. These fail when a game update
/// changes the tables in a way that leaves entries without lines, which is the sign the guide needs another look.
/// Without the dump on the machine they check nothing.
/// </summary>
[Trait("Category", "GameData")]
public class GameDataTests
{
    private static readonly Guide? English = DumpTables.Tables is { } tables ? GuideBuilder.Build(tables, false) : null;

    private static int Without(int tab) => English!.Tab(tab).Values.Count(lines => lines.Count == 1 && lines[0] == Words.NoSource.En);

    [Theory]
    [InlineData(Guide.Food, 150, 5)]
    [InlineData(Guide.Dish, 400, 0)]
    [InlineData(Guide.Plant, 30, 0)]
    [InlineData(Guide.Prey, 20, 0)]
    [InlineData(Guide.Craft, 150, 0)]
    [InlineData(Guide.Furniture, 100, 2)]
    [InlineData(Guide.Decor, 15, 0)]
    [InlineData(Guide.Bartend, 30, 0)]
    public void Every_tab_has_its_entries_and_nearly_all_of_them_have_lines(int tab, int atLeast, int withoutAtMost)
    {
        if (English == null) return;

        Assert.True(English.Tab(tab).Count >= atLeast, $"tab {tab} has {English.Tab(tab).Count} entries");
        Assert.True(Without(tab) <= withoutAtMost, $"tab {tab} has {Without(tab)} entries with no line");
    }

    [Fact]
    public void No_line_names_the_map_point_players_cannot_visit_or_leaves_a_blank_to_fill()
    {
        if (English == null) return;

        for (var tab = 0; tab < Guide.TabCount; tab++)
        {
            foreach (var entry in English.Tab(tab))
            {
                Assert.NotEmpty(entry.Value);

                foreach (var line in entry.Value)
                {
                    Assert.DoesNotContain("Gas Station", line);
                    Assert.DoesNotContain("{0}", line);
                    Assert.False(string.IsNullOrWhiteSpace(line));
                    Assert.False(line.EndsWith(": ", StringComparison.Ordinal), line);
                }
            }
        }
    }

    [Fact]
    public void Known_entries_read_the_way_the_tables_say()
    {
        if (English == null) return;

        // Hardtack: sold at the Discount Mart before the disaster.
        Assert.Contains("Buy before the disaster: Discount Mart", English.Tab(Guide.Food)[2101]);
        // Large Solar Panel recipe 310: craftable from Crafting level 1 once a quest has shown it.
        Assert.Contains("Needs Crafting proficiency Lv1", English.Tab(Guide.Craft)[310]);
        Assert.Contains(English.Tab(Guide.Craft)[310], line => line.StartsWith("The recipe shows up after the event: ", StringComparison.Ordinal));
        // The Mouse: caught in traps, and one of the animals that run around.
        Assert.Contains(English.Tab(Guide.Prey)[30000], line => line.StartsWith("Catch with a trap: ", StringComparison.Ordinal));
        Assert.Contains(English.Tab(Guide.Prey)[30000], line => line.StartsWith("Catch one running around: ", StringComparison.Ordinal));
        // Whiskey Highball, drink recipe 1: one Whisky and two Soda Water, served over ice.
        Assert.Equal(new[] { "Mix at a Bar Counter: Whisky, Soda Water x2", "Serve it: Add Ice" }, English.Tab(Guide.Bartend)[1]);
        Assert.Equal("Whiskey Highball", English.Names(Guide.Bartend)[1]);
    }

    [Fact]
    public void Recipe_books_and_furniture_planning_read_the_way_the_tables_say()
    {
        if (DumpTables.Tables is not { } tables || English == null) return;

        var winter = GuideBuilder.Build(tables, false, isWinterSave: true);

        // Large Solar Panel recipe 310: in the Rooftop Solar book, and on a Winter save sold in Furniture Planning for 25
        // Survival Points after recipe 309, from Crafting level 3, with no level table line.
        Assert.Contains("Recipe unlocked by reading: Rooftop Solar", English.Tab(Guide.Craft)[310]);
        Assert.Contains("Buy the recipe in Furniture Planning for 25 Survival Points", winter.Tab(Guide.Craft)[310]);
        Assert.Contains("Get these recipes first: Medium Solar Panel Package", winter.Tab(Guide.Craft)[310]);
        Assert.Contains("Furniture Planning sells it from Crafting proficiency Lv3", winter.Tab(Guide.Craft)[310]);
        Assert.DoesNotContain(winter.Tab(Guide.Craft)[310], line => line.StartsWith("Needs ", StringComparison.Ordinal));
        Assert.DoesNotContain(English.Tab(Guide.Craft)[310], line => line.Contains("Furniture Planning", StringComparison.Ordinal));
        // Cooking recipe 1001 is in the Chinese Banquet book.
        Assert.Contains("Recipe unlocked by reading: Chinese Banquet", English.Tab(Guide.Dish)[1001]);
        Assert.Equal(English.Tab(Guide.Craft).Count, winter.Tab(Guide.Craft).Count);
    }

    [Fact]
    public void Every_drink_says_what_goes_in_and_how_to_serve_it()
    {
        if (English == null) return;

        foreach (var drink in English.Tab(Guide.Bartend))
        {
            Assert.Equal(2, drink.Value.Count);
            Assert.StartsWith("Mix at a Bar Counter: ", drink.Value[0], StringComparison.Ordinal);
            Assert.DoesNotContain("#", drink.Value[0]);
            Assert.StartsWith("Serve it: ", drink.Value[1], StringComparison.Ordinal);
        }
    }

    [Fact]
    public void A_whole_tab_stays_small_enough_to_send_in_one_call()
    {
        if (English == null) return;

        for (var tab = 0; tab < Guide.TabCount; tab++) Assert.True(PageCalls.Lines(tab, 1, English.Tab(tab), English.Names(tab)).Length < 200_000, $"tab {tab}");
    }

    [Fact]
    public void The_chinese_guide_has_the_same_entries()
    {
        if (DumpTables.Tables == null || English == null) return;

        var chinese = GuideBuilder.Build(DumpTables.Tables, true);

        for (var tab = 0; tab < Guide.TabCount; tab++) Assert.Equal(English.Tab(tab).Count, chinese.Tab(tab).Count);
    }
}
