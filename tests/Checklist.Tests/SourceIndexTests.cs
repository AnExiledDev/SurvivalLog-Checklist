using Checklist.Core;
using Xunit;

namespace Checklist.Tests;

public class SourceIndexTests
{
    private static SourceIndex Index(params PlaceRow[] places)
    {
        var tables = new GameTables();

        foreach (var place in places) tables.Places[place.Id] = place;

        return SourceIndex.Build(tables);
    }

    private static PlaceRow Place(int id, string name, int kind, int type = 2, int parent = 0) => new(id, name, kind, type, parent, 0, Array.Empty<int>());

    [Fact]
    public void A_store_an_exploration_location_and_a_camp_go_by_their_names()
    {
        var index = Index(Place(2, "Discount Mart", 1), Place(1004, "Deserted Supermarket", 2, parent: 1004), Place(1100, "Survivor Camp", 3));

        Assert.Equal("Discount Mart", index.PlaceName(2));
        Assert.Equal("Deserted Supermarket", index.PlaceName(1004));
        Assert.Equal("Survivor Camp", index.PlaceName(1100));
    }

    [Fact]
    public void A_room_of_a_bigger_place_goes_by_that_places_name()
    {
        var index = Index(Place(1003, "Tech Company", 2, parent: 1003), Place(10032, "Office", 0, parent: 1003));

        Assert.Equal("Tech Company", index.PlaceName(10032));
    }

    // Player text never names a place the player cannot go to.
    [Fact]
    public void The_unused_map_point_and_its_rooms_are_never_named()
    {
        var index = Index(Place(1001, "Gas Station", 2, parent: 1001), Place(10011, "Back Room", 0, parent: 1001));

        Assert.Null(index.PlaceName(1001));
        Assert.Null(index.PlaceName(10011));
    }

    [Fact]
    public void A_story_scene_a_nameless_place_and_an_unknown_id_are_never_named()
    {
        var index = Index(Place(7, "Neighbor's Home", 1, type: 3), Place(9, " ", 1));

        Assert.Null(index.PlaceName(7));
        Assert.Null(index.PlaceName(9));
        Assert.Null(index.PlaceName(12345));
    }

    [Fact]
    public void An_item_at_the_unused_map_point_gets_no_line_from_it()
    {
        var tables = new GameTables();

        tables.Places[1001] = Place(1001, "Gas Station", 2, parent: 1001);
        tables.Placements.Add(new PlacementRow(0, 1001, 0, 0, 0, new[] { 2101 }));

        Assert.Null(SourceIndex.Build(tables).Of(2101, SourceKind.Loot));
    }

    [Theory]
    [InlineData("Event_20300_Choice", 20300)]
    [InlineData("Event_10341", 10341)]
    [InlineData("Event_", 0)]
    [InlineData("Commission_25_Def", 0)]
    [InlineData("AnEvent_5", 0)]
    [InlineData(null, 0)]
    public void The_event_a_source_names_is_the_number_after_its_prefix(string? source, int expected)
    {
        Assert.Equal(expected, SourceIndex.RewardEvents.EventIdIn(source));
    }

    [Fact]
    public void Recipes_that_make_an_item_come_lowest_id_first_and_once_each()
    {
        var tables = new GameTables();

        tables.Crafts[9] = new CraftRow(9, "B", false, Array.Empty<int>(), new[] { 5, 5 }, 0, 0);
        tables.Crafts[3] = new CraftRow(3, "A", false, Array.Empty<int>(), new[] { 5 }, 0, 0);

        Assert.Equal(new[] { 3, 9 }, SourceIndex.Build(tables).CraftsMaking(5));
        Assert.Empty(SourceIndex.Build(tables).CraftsMaking(6));
    }
}
