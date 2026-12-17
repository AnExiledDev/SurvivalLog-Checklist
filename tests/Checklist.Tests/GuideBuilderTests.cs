using Checklist.Core;
using Xunit;

namespace Checklist.Tests;

/// <summary>The guide's lines on small made-up tables, one way of getting something at a time.</summary>
public class GuideBuilderTests
{
    private const int Bread = 2101;
    private const int Mouse = 30000;
    private const int Seeds = 15024;

    private readonly GameTables _tables = new();

    public GuideBuilderTests()
    {
        _tables.Items[Bread] = Item(Bread, "Bread", category: 1);
        _tables.Places[2] = new PlaceRow(2, "Discount Mart", 1, 2, 0, 0, Array.Empty<int>());
        _tables.Places[1004] = new PlaceRow(1004, "Deserted Supermarket", 2, 2, 1004, 0, Array.Empty<int>());
    }

    private static ItemRow Item(int id, string name, int category = 9, bool inCodex = true, int prey = 0, int plant = 0, int furniture = 0, int cut = 0) =>
        new(id, name, category, inCodex, prey, plant, furniture, cut);

    private static int[] Ids(params int[] ids) => ids;

    private IReadOnlyList<string> Lines(int tab, int id, bool isChinese = false) => GuideBuilder.Build(_tables, isChinese).Tab(tab)[id];

    private void Shop(int place, params int[] items)
    {
        var id = 100 + _tables.Shops.Count;

        _tables.Shops[id] = new StockRow(id, items, Array.Empty<int>());
        _tables.Placements.Add(new PlacementRow(0, place, id, 0, 0, Array.Empty<int>()));
    }

    [Fact]
    public void A_food_nothing_gives_says_so_instead_of_showing_an_empty_list()
    {
        Assert.Equal(new[] { "The game's data doesn't say how to get this." }, Lines(Guide.Food, Bread));
        Assert.Equal(new[] { Words.NoSource.Zh }, Lines(Guide.Food, Bread, isChinese: true));
    }

    [Fact]
    public void Only_food_in_the_codex_is_on_the_food_tab()
    {
        _tables.Items[1] = Item(1, "Wire", category: 9);
        _tables.Items[2] = Item(2, "Test Food", category: 1, inCodex: false);

        var food = GuideBuilder.Build(_tables, false).Tab(Guide.Food);

        Assert.Equal(new[] { Bread }, food.Keys);
    }

    [Fact]
    public void A_shop_before_the_disaster_is_named_by_its_place()
    {
        Shop(2, Bread);

        Assert.Equal(new[] { "Buy before the disaster: Discount Mart" }, Lines(Guide.Food, Bread));
        Assert.Equal(new[] { "灾前购买：Discount Mart" }, Lines(Guide.Food, Bread, isChinese: true));
    }

    [Fact]
    public void A_shop_that_draws_from_a_loot_group_sells_what_the_group_holds()
    {
        _tables.Groups[5001] = Ids(Bread);
        _tables.Shops[7] = new StockRow(7, Array.Empty<int>(), Ids(5001));
        _tables.Placements.Add(new PlacementRow(0, 2, 7, 0, 0, Array.Empty<int>()));

        Assert.Equal(new[] { "Buy before the disaster: Discount Mart" }, Lines(Guide.Food, Bread));
    }

    [Fact]
    public void Containers_ground_loot_and_camps_each_get_their_line_in_a_fixed_order()
    {
        _tables.Furniture[500] = new FurnitureRow(500, "Shelf", false, new[] { 0, 0, 8001, 0, 0 });
        _tables.Groups[8001] = Ids(Bread);
        _tables.Groups[8002] = Ids(Bread);
        _tables.Placements.Add(new PlacementRow(500, 1004, 0, 0, 0, Array.Empty<int>()));
        _tables.GroundLoot[36] = 8002;
        _tables.Places[1004] = new PlaceRow(1004, "Deserted Supermarket", 2, 2, 1004, 0, Ids(36));
        _tables.Shops[911] = new StockRow(911, Ids(Bread), Array.Empty<int>());
        _tables.Places[1100] = new PlaceRow(1100, "Survivor Camp", 3, 2, 0, 911, Array.Empty<int>());
        Shop(2, Bread);

        Assert.Equal(new[]
        {
            "Buy before the disaster: Discount Mart",
            "Search containers: Deserted Supermarket",
            "Pick up off the ground: Deserted Supermarket",
            "Trade at a camp: Survivor Camp",
        }, Lines(Guide.Food, Bread));
    }

    [Fact]
    public void Items_put_in_a_container_and_packages_left_in_it_count_as_searching_it()
    {
        _tables.Items[2] = Item(2, "Jam", category: 1);
        _tables.Packages[30014] = new StockRow(30014, Ids(2), Array.Empty<int>());
        _tables.Placements.Add(new PlacementRow(0, 1004, 0, 0, 30014, Ids(Bread)));

        Assert.Equal(new[] { "Search containers: Deserted Supermarket" }, Lines(Guide.Food, Bread));
        Assert.Equal(new[] { "Search containers: Deserted Supermarket" }, Lines(Guide.Food, 2));
    }

    [Fact]
    public void A_place_is_named_once_however_many_shelves_hold_the_item()
    {
        Shop(2, Bread);
        Shop(2, Bread, Bread);

        Assert.Equal(new[] { "Buy before the disaster: Discount Mart" }, Lines(Guide.Food, Bread));
    }

    [Fact]
    public void A_long_list_names_the_first_four_and_counts_the_rest()
    {
        for (var place = 10; place < 17; place++)
        {
            _tables.Places[place] = new PlaceRow(place, "Store " + place, 1, 2, 0, 0, Array.Empty<int>());
            Shop(place, Bread);
        }

        Assert.Equal(new[] { "Buy before the disaster: Store 10, Store 11, Store 12, Store 13 and 3 more" }, Lines(Guide.Food, Bread));
        Assert.Equal(new[] { "灾前购买：Store 10, Store 11, Store 12, Store 13 等，另有 3 个" }, Lines(Guide.Food, Bread, isChinese: true));
    }

    [Fact]
    public void Trades_with_nobody_to_name_are_one_plain_line_each()
    {
        _tables.Shops[901] = new StockRow(901, Ids(Bread), Array.Empty<int>());
        _tables.PhoneShops.Add(901);
        _tables.TraderStocks.Add(Ids(Bread));
        _tables.AidRewards.Add(Ids(Bread));

        Assert.Equal(new[] { "Trade with a phone contact", "Trade with a stranger", "Reward for an Aid Platform commission" }, Lines(Guide.Food, Bread));
    }

    [Fact]
    public void An_event_reward_names_the_event_whichever_of_its_reward_sets_holds_the_item()
    {
        _tables.Groups[8100] = Ids(Bread);
        _tables.Packages[30001] = new StockRow(30001, Ids(Bread), Array.Empty<int>());
        _tables.Rewards[1] = Reward(1, items: Ids(Bread));
        _tables.Rewards[2] = Reward(2, packages: Ids(30001));
        _tables.Rewards[3] = Reward(3, group: 8100);
        _tables.Events.Add(new EventRow(40001, "A Knock at the Door", Ids(1, 0, 0)));
        _tables.Events.Add(new EventRow(40002, "From the Camp", Ids(0, 2, 0)));
        _tables.Events.Add(new EventRow(40003, "Too Late", Ids(0, 0, 3)));

        Assert.Equal(new[] { "Event reward: A Knock at the Door, From the Camp, Too Late" }, Lines(Guide.Food, Bread));
    }

    [Fact]
    public void A_reward_set_no_event_points_at_is_traced_through_the_event_its_source_names()
    {
        _tables.Rewards[1] = Reward(1, items: Ids(Bread), source: "Event_20300_Choice_A");
        _tables.Rewards[2] = Reward(2, items: Ids(Bread), source: "NpcDialogue_Item");
        _tables.Events.Add(new EventRow(20300, "Supply Drop", Array.Empty<int>()));

        Assert.Equal(new[] { "Event reward: Supply Drop" }, Lines(Guide.Food, Bread));
    }

    [Fact]
    public void An_event_with_no_name_is_not_listed()
    {
        _tables.Rewards[1] = Reward(1, items: Ids(Bread));
        _tables.Events.Add(new EventRow(40001, "", Ids(1, 0, 0)));

        Assert.Equal(new[] { Words.NoSource.En }, Lines(Guide.Food, Bread));
    }

    [Fact]
    public void A_zombie_wave_reward_is_its_own_line()
    {
        _tables.Rewards[71001] = Reward(71001, items: Ids(Bread));
        _tables.WaveRewards.Add(71001);

        Assert.Equal(new[] { "Reward for driving off a zombie wave" }, Lines(Guide.Food, Bread));
    }

    // Since 1.2 the animals that run around show up on trips and in some places before the disaster too, not only at
    // home, and catching one counts for its prey entry wherever it is.
    [Fact]
    public void Prey_lists_its_traps_and_the_animals_seen_running_around()
    {
        _tables.Items[Mouse] = Item(Mouse, "Mouse", category: 20, prey: 1);
        _tables.Traps.Add(new TrapRow(1, "Simple Mousetrap", Ids(Mouse)));
        _tables.Traps.Add(new TrapRow(2, "Live Capture Cage", Ids(Mouse, 30001)));
        _tables.Visitors.Add(new VisitorRow("House Mouse", Mouse));

        Assert.Equal(new[] { "Catch with a trap: Simple Mousetrap, Live Capture Cage", "Catch one running around: House Mouse" }, Lines(Guide.Prey, Mouse));
        Assert.Equal(new[] { "陷阱捕获：Simple Mousetrap, Live Capture Cage", "抓住跑来跑去的动物：House Mouse" }, Lines(Guide.Prey, Mouse, isChinese: true));
        Assert.False(GuideBuilder.Build(_tables, false).Tab(Guide.Food).ContainsKey(Mouse));
    }

    [Fact]
    public void Prey_that_is_also_food_is_on_both_tabs()
    {
        _tables.Items[Mouse] = Item(Mouse, "Mouse", category: 1, prey: 1);

        var guide = GuideBuilder.Build(_tables, false);

        Assert.True(guide.Tab(Guide.Food).ContainsKey(Mouse));
        Assert.True(guide.Tab(Guide.Prey).ContainsKey(Mouse));
    }

    [Fact]
    public void A_harvest_and_a_cut_name_what_to_harvest_and_what_to_cut()
    {
        _tables.Plants[22] = new PlantRow(22, "Wheat", true, Ids(Bread));
        _tables.Items[2308] = Item(2308, "Loaf", category: 1, cut: Bread);

        Assert.Equal(new[] { "Harvest: Wheat", "Cut up: Loaf" }, Lines(Guide.Food, Bread));
    }

    [Fact]
    public void A_plant_names_its_seed_and_where_the_seed_comes_from_but_not_its_own_harvest()
    {
        _tables.Items[Seeds] = Item(Seeds, "Spinach Seeds", category: 10, plant: 22);
        _tables.Plants[22] = new PlantRow(22, "Spinach", true, Ids(2530, Seeds));
        Shop(2, Seeds);

        Assert.Equal(new[] { "Grow it from: Spinach Seeds", "Buy before the disaster: Discount Mart" }, Lines(Guide.Plant, 22));
    }

    [Fact]
    public void A_plant_outside_the_codex_is_left_out()
    {
        _tables.Plants[1] = new PlantRow(1, "Test Plant", false, Array.Empty<int>());

        Assert.Empty(GuideBuilder.Build(_tables, false).Tab(Guide.Plant));
    }

    [Fact]
    public void A_recipe_lists_its_materials_counted_and_the_crafting_level_it_needs()
    {
        _tables.Items[20001] = Item(20001, "Scrap Metal");
        _tables.Items[20104] = Item(20104, "Wire");
        _tables.Crafts[310] = new CraftRow(310, "Large Solar Panel", true, Ids(20001, 20104, 20001, 20001), Ids(14011), 3, 3);

        Assert.Equal(new[] { "Materials: Scrap Metal x3, Wire", "Needs Crafting proficiency Lv3" }, Lines(Guide.Craft, 310));
        Assert.Equal(new[] { "材料：Scrap Metal x3, Wire", "需要制造熟练度 Lv3" }, Lines(Guide.Craft, 310, isChinese: true));
    }

    [Fact]
    public void A_recipe_shown_earlier_than_it_can_be_made_says_both_levels()
    {
        _tables.Crafts[1] = new CraftRow(1, "Paper Ball", true, Array.Empty<int>(), Ids(5), 1, 2);

        Assert.Equal(new[] { "Needs Crafting proficiency Lv2", "The recipe shows up at Crafting proficiency Lv1" }, Lines(Guide.Craft, 1));
    }

    [Fact]
    public void A_recipe_names_the_event_card_milestone_and_level_table_that_unlock_it()
    {
        _tables.Crafts[346] = new CraftRow(346, "Sink", true, Array.Empty<int>(), Ids(5), 0, 0);
        _tables.Rewards[6237] = Reward(6237, unlockedCrafts: Ids(346));
        _tables.Events.Add(new EventRow(40421, "Assemble Solar Panels", Ids(6237, 0, 0)));
        _tables.Cards.Add(new CardRow("Plumbing System", false, Ids(346)));
        _tables.Cards.Add(new CardRow("Slow Baking", true, Ids(346)));
        _tables.Milestones.Add(new MilestoneRow(31, "Creator", "Craft 90 types of items.", 2, 346));
        _tables.Milestones.Add(new MilestoneRow(3, "Apprentice Chef", "Cook 5 different dishes.", 1, 346));
        _tables.Levels.Add(new LevelRow(Skill.Defense, 2, Ids(346)));
        _tables.Levels.Add(new LevelRow(Skill.Trapping, 5, Ids(205)));

        Assert.Equal(new[]
        {
            "Needs Defense proficiency Lv2",
            "Recipe unlocked by the event: Assemble Solar Panels",
            "Recipe unlocked by the Survival Planning card: Plumbing System",
            "Recipe unlocked by the Codex milestone: Creator (Craft 90 types of items.)",
        }, Lines(Guide.Craft, 346));
    }

    [Fact]
    public void A_recipe_an_event_only_shows_says_shown_and_one_it_also_unlocks_says_unlocked_once()
    {
        _tables.Crafts[308] = new CraftRow(308, "Small Solar Panel", true, Array.Empty<int>(), Ids(5), 0, 1);
        _tables.Crafts[309] = new CraftRow(309, "Vase", true, Array.Empty<int>(), Ids(6), 0, 0);
        _tables.Rewards[1] = Reward(1, shownCrafts: Ids(308, 309), unlockedCrafts: Ids(309));
        _tables.Events.Add(new EventRow(40421, "Assemble Solar Panels", Ids(1, 0, 0)));

        Assert.Equal(new[] { "Needs Crafting proficiency Lv1", "The recipe shows up after the event: Assemble Solar Panels" }, Lines(Guide.Craft, 308));
        Assert.Equal(new[] { "Recipe unlocked by the event: Assemble Solar Panels" }, Lines(Guide.Craft, 309));
    }

    [Fact]
    public void On_a_winter_save_a_recipe_sold_in_furniture_planning_names_its_price_the_recipes_before_it_and_its_level_instead_of_the_level_tables()
    {
        PlannedSolarPanel();

        Assert.Equal(new[]
        {
            "Buy the recipe in Furniture Planning for 25 Survival Points",
            "Get these recipes first: Vase",
            "Furniture Planning sells it from Crafting proficiency Lv3",
            "Recipe unlocked by the event: Assemble Solar Panels",
        }, GuideBuilder.Build(_tables, false, isWinterSave: true).Tab(Guide.Craft)[310]);
        Assert.Contains("在家具规划花 25 生存点购买配方", GuideBuilder.Build(_tables, true, isWinterSave: true).Tab(Guide.Craft)[310]);
    }

    [Fact]
    public void On_an_autumn_save_the_same_recipe_keeps_its_levels_and_furniture_planning_is_not_mentioned()
    {
        PlannedSolarPanel();

        Assert.Equal(new[]
        {
            "Needs Defense proficiency Lv2",
            "Needs Crafting proficiency Lv3",
            "Recipe unlocked by the event: Assemble Solar Panels",
            "The recipe shows up at Crafting proficiency Lv1",
        }, Lines(Guide.Craft, 310));
    }

    [Fact]
    public void A_recipe_furniture_planning_gives_away_or_the_story_hands_out_is_not_said_to_be_for_sale()
    {
        _tables.Crafts[311] = new CraftRow(311, "Rain Barrel", true, Array.Empty<int>(), Ids(5), 0, 2);
        _tables.Plan[311] = new PlanRow(311, 0, Array.Empty<int>());
        _tables.Crafts[300] = new CraftRow(300, "Small Flower Pot", true, Array.Empty<int>(), Ids(6), 0, 1);
        _tables.Plan[300] = new PlanRow(300, 10, Ids(0));
        _tables.Rewards[1] = Reward(1, unlockedCrafts: Ids(300));
        _tables.Events.Add(new EventRow(66025, "A New Start", Ids(1, 0, 0)));

        var crafts = GuideBuilder.Build(_tables, false, isWinterSave: true).Tab(Guide.Craft);

        Assert.Equal(new[] { "Needs Crafting proficiency Lv2" }, crafts[311]);
        Assert.Equal(new[] { "Recipe unlocked by the event: A New Start" }, crafts[300]);
    }

    [Fact]
    public void A_recipe_book_names_itself_on_the_workbench_recipes_it_unlocks()
    {
        _tables.Items[3060] = Item(3060, "Container Gardening", inCodex: false);
        _tables.Items[3074] = Item(3074, "Chinese Banquet", inCodex: false);
        _tables.Crafts[370] = new CraftRow(370, "Rich Soil Pot", true, Array.Empty<int>(), Ids(5), 0, 0);
        _tables.Books.Add(new BookRow(3060, BookKind.Crafting, Ids(370, 371)));
        _tables.Books.Add(new BookRow(3074, BookKind.Cooking, Ids(370)));

        Assert.Equal(new[] { "Recipe unlocked by reading: Container Gardening" }, Lines(Guide.Craft, 370));
    }

    [Fact]
    public void A_cooking_book_unlocks_a_dish_and_a_book_that_only_shows_it_says_shown()
    {
        _tables.Items[3074] = Item(3074, "Chinese Banquet", inCodex: false);
        _tables.Items[3081] = Item(3081, "Home Cooking Notes", inCodex: false);
        _tables.Items[3060] = Item(3060, "Container Gardening", inCodex: false);
        _tables.Dishes[1001] = new DishRow(1001, "Kung Pao Chicken", Array.Empty<int>(), Array.Empty<int>(), 0, 0, 0);
        _tables.Dishes[1002] = new DishRow(1002, "Fried Rice", Array.Empty<int>(), Array.Empty<int>(), 0, 0, 0);
        _tables.Books.Add(new BookRow(3074, BookKind.Cooking, Ids(1001)));
        _tables.Books.Add(new BookRow(3081, BookKind.ShowsCooking, Ids(1002)));
        _tables.Books.Add(new BookRow(3060, BookKind.Crafting, Ids(1001, 1002)));

        var dishes = GuideBuilder.Build(_tables, false).Tab(Guide.Dish);

        Assert.Equal(new[] { "Recipe unlocked by reading: Chinese Banquet" }, dishes[1001]);
        Assert.Equal(new[] { "The recipe shows up after reading: Home Cooking Notes" }, dishes[1002]);
    }

    [Theory]
    [InlineData("Production", BookKind.Crafting)]
    [InlineData("Cooking", BookKind.Cooking)]
    [InlineData("CookingShow", BookKind.ShowsCooking)]
    public void A_book_effect_reads_its_kind_and_recipe_ids_the_way_the_game_does(string kind, BookKind expected)
    {
        var book = BookUnlock.Read(3060, kind, " 370; 0;x;371 ");

        Assert.NotNull(book);
        Assert.Equal(expected, book.Kind);
        Assert.Equal(new[] { 370, 371 }, book.Recipes);
    }

    [Theory]
    [InlineData("Talent", "10011")]
    [InlineData("production", "370")]
    [InlineData("Production", "")]
    [InlineData(null, "370")]
    public void Card_books_unknown_kinds_and_books_with_no_recipes_are_left_out(string? kind, string recipes)
    {
        Assert.Null(BookUnlock.Read(3087, kind, recipes));
    }

    [Fact]
    public void The_buy_gate_setting_maps_each_track_to_its_proficiency_and_a_later_entry_wins()
    {
        var gates = PlanBuyGates.Read("1:3:205|310;2:2:370;4:2:402;5:4:90002;3:2:999;1:0:1;bad;1:4:205");

        Assert.Equal(new BuyGate(Skill.Crafting, 4), gates[205]);
        Assert.Equal(new BuyGate(Skill.Crafting, 3), gates[310]);
        Assert.Equal(new BuyGate(Skill.Planting, 2), gates[370]);
        Assert.Equal(new BuyGate(Skill.Defense, 2), gates[402]);
        Assert.Equal(new BuyGate(Skill.Trapping, 4), gates[90002]);
        Assert.False(gates.ContainsKey(999));
        Assert.False(gates.ContainsKey(1));
        Assert.Empty(PlanBuyGates.Read(null));
    }

    /// <summary>Recipe 310 as the 1.2 tables have it: on the Defense table, a Crafting level, a plan price and a buy gate.</summary>
    private void PlannedSolarPanel()
    {
        _tables.Crafts[309] = new CraftRow(309, "Vase", true, Array.Empty<int>(), Ids(6), 0, 0);
        _tables.Crafts[310] = new CraftRow(310, "Large Solar Panel", true, Array.Empty<int>(), Ids(5), 1, 3);
        _tables.Levels.Add(new LevelRow(Skill.Defense, 2, Ids(310)));
        _tables.Plan[310] = new PlanRow(310, 25, Ids(309, 0));
        _tables.BuyGates[310] = new BuyGate(Skill.Crafting, 3);
        _tables.Rewards[1] = Reward(1, unlockedCrafts: Ids(310));
        _tables.Events.Add(new EventRow(40421, "Assemble Solar Panels", Ids(1, 0, 0)));
    }

    [Fact]
    public void A_dish_is_listed_under_the_lowest_recipe_that_makes_it_with_each_recipes_ingredients()
    {
        _tables.Items[2501] = Item(2501, "Tomato", category: 1);
        _tables.Items[2504] = Item(2504, "Egg", category: 1);
        _tables.FoodTags[1] = "Staple Food";
        _tables.Dishes[2002] = new DishRow(2002, "Noodles", Ids(1), Ids(2501), 12291, 0, 3);
        _tables.Dishes[2001] = new DishRow(2001, "Noodles", Array.Empty<int>(), Ids(2501, 2504, 2504), 12291, 0, 2);
        _tables.Dishes[2003] = new DishRow(2003, "Soup", Ids(1, 1), Array.Empty<int>(), 12295, 0, 0);
        _tables.Milestones.Add(new MilestoneRow(3, "Apprentice Chef", "", 1, 2003));
        _tables.Cards.Add(new CardRow("Slow Baking", true, Ids(2003)));

        var dishes = GuideBuilder.Build(_tables, false).Tab(Guide.Dish);

        Assert.Equal(new[] { 2001, 2003 }, dishes.Keys.OrderBy(id => id));
        Assert.Equal(new[] { "Cook with: Tomato, Egg x2", "Cook with: Tomato, any Staple Food", "Needs Cooking proficiency Lv2" }, dishes[2001]);
        Assert.Equal(new[]
        {
            "Cook with: any Staple Food, any Staple Food",
            "Recipe unlocked by the Survival Planning card: Slow Baking",
            "Recipe unlocked by the Codex milestone: Apprentice Chef",
        }, dishes[2003]);
    }

    [Fact]
    public void A_recipe_with_no_dish_item_is_its_own_entry()
    {
        _tables.Dishes[100] = new DishRow(100, "Mush", Array.Empty<int>(), Array.Empty<int>(), 0, 0, 1);
        _tables.Dishes[101] = new DishRow(101, "Mush", Array.Empty<int>(), Array.Empty<int>(), 0, 0, 1);

        Assert.Equal(new[] { 100, 101 }, GuideBuilder.Build(_tables, false).Tab(Guide.Dish).Keys.OrderBy(id => id));
    }

    [Fact]
    public void Furniture_is_found_through_its_packages_in_any_colour_and_names_one_recipe()
    {
        _tables.Furniture[204] = new FurnitureRow(204, "Storage Rack", true, new int[5]);
        _tables.Items[14001] = Item(14001, "Storage Rack Package", furniture: 204);
        _tables.Items[14002] = Item(14002, "Red Storage Rack Package", furniture: 204);
        _tables.FurnitureShops[1] = new StockRow(1, Ids(204), Array.Empty<int>());
        _tables.Placements.Add(new PlacementRow(0, 2, 0, 1, 0, Array.Empty<int>()));
        _tables.Placements.Add(new PlacementRow(0, 1004, 0, 0, 0, Ids(14002)));
        _tables.Crafts[305] = new CraftRow(305, "Storage Rack Package", false, Array.Empty<int>(), Ids(14001), 3, 3);
        _tables.Crafts[1305] = new CraftRow(1305, "Red Storage Rack Package", false, Array.Empty<int>(), Ids(14002), 0, 0);

        Assert.Equal(new[]
        {
            "Buy before the disaster: Discount Mart",
            "Search containers: Deserted Supermarket",
            "Craft at a workbench: Storage Rack Package",
            "Needs Crafting proficiency Lv3",
        }, Lines(Guide.Furniture, 204));
    }

    [Fact]
    public void Furniture_with_no_package_and_no_shop_says_the_tables_list_nothing()
    {
        _tables.Furniture[801] = new FurnitureRow(801, "Fueled Stove", true, new int[5]);
        _tables.Furniture[802] = new FurnitureRow(802, "Wall", false, new int[5]);

        var furniture = GuideBuilder.Build(_tables, false).Tab(Guide.Furniture);

        Assert.Equal(new[] { 801 }, furniture.Keys);
        Assert.Equal(new[] { Words.NoSource.En }, furniture[801]);
    }

    [Fact]
    public void Decor_starts_with_the_line_the_game_has_for_it_then_where_its_item_comes_from()
    {
        _tables.Items[20913] = Item(20913, "Wallpaper: Red Brick");
        _tables.Styles.Add(new StyleRow(13, 20913, "Can be crafted at a workbench"));
        _tables.Crafts[443] = new CraftRow(443, "Wallpaper: Red Brick", true, Array.Empty<int>(), Ids(20913), 0, 0);
        _tables.Cards.Add(new CardRow("Old Red Brick Wall", false, Ids(443)));

        Assert.Equal(new[]
        {
            "Can be crafted at a workbench",
            "Craft at a workbench: Wallpaper: Red Brick",
            "Recipe unlocked by the Survival Planning card: Old Red Brick Wall",
        }, Lines(Guide.Decor, 13));
    }

    // The game blanks every locked entry's name before the Codex page sees it, so the guide carries the names the
    // Codex would show once the entry is unlocked, keyed the way each tab keys its entries.
    [Fact]
    public void Every_tab_names_its_entries_the_way_the_codex_does_once_they_are_unlocked()
    {
        _tables.Items[Mouse] = Item(Mouse, "Mouse", category: 1, prey: 1);
        _tables.Plants[22] = new PlantRow(22, "Spinach", true, Array.Empty<int>());
        _tables.Crafts[310] = new CraftRow(310, "Large Solar Panel", true, Array.Empty<int>(), Array.Empty<int>(), 0, 0);
        _tables.Items[12291] = Item(12291, "Noodle Bowl", category: 1, inCodex: false);
        _tables.Dishes[2001] = new DishRow(2001, "Noodles", Array.Empty<int>(), Array.Empty<int>(), 12291, 0, 0);
        _tables.Dishes[2006] = new DishRow(2006, " ", Array.Empty<int>(), Array.Empty<int>(), 0, 0, 0);
        _tables.Furniture[204] = new FurnitureRow(204, "Storage Rack", true, new int[5]);
        _tables.Items[20913] = Item(20913, "Wallpaper: Red Brick");
        _tables.Styles.Add(new StyleRow(13, 20913, "Can be crafted at a workbench"));
        _tables.Styles.Add(new StyleRow(14, 0, "From an event"));

        var guide = GuideBuilder.Build(_tables, false);

        Assert.Equal("Bread", guide.Names(Guide.Food)[Bread]);
        Assert.Equal("Mouse", guide.Names(Guide.Food)[Mouse]);
        Assert.Equal("Mouse", guide.Names(Guide.Prey)[Mouse]);
        Assert.Equal("Spinach", guide.Names(Guide.Plant)[22]);
        Assert.Equal("Large Solar Panel", guide.Names(Guide.Craft)[310]);
        Assert.Equal("Noodles", guide.Names(Guide.Dish)[2001]);
        Assert.Equal("Storage Rack", guide.Names(Guide.Furniture)[204]);
        Assert.Equal("Wallpaper: Red Brick", guide.Names(Guide.Decor)[13]);
        // A nameless entry sends no name, so the page keeps its ??? instead of showing a blank.
        Assert.False(guide.Names(Guide.Dish).ContainsKey(2006));
        Assert.False(guide.Names(Guide.Decor).ContainsKey(14));
    }

    // The Bar Counter knows a drink by the ingredients poured in. The amounts and the serving style decide how good it
    // turns out, so the lines give the whole recipe: each ingredient with how many it takes, then how to serve it.
    [Fact]
    public void A_drink_lists_its_ingredients_with_amounts_and_how_to_serve_it()
    {
        Drinks();

        Assert.Equal(new[] { "Mix at a Bar Counter: Whisky, Soda Water x2", "Serve it: Add Ice" }, Lines(Guide.Bartend, 1));
        Assert.Equal(new[] { "在调酒台调制：Whisky, Soda Water x2", "饮用方式：加冰" }, Lines(Guide.Bartend, 1, isChinese: true));
        Assert.Equal(new[] { "Mix at a Bar Counter: Yellow Wine x3", "Serve it: Warm" }, Lines(Guide.Bartend, 25));
        Assert.Equal("Whiskey Highball", GuideBuilder.Build(_tables, false).Names(Guide.Bartend)[1]);
    }

    // The serving style is the recipe's Finish value, in the order the Bar Counter lists them.
    [Theory]
    [InlineData(0, "Neat", "直饮")]
    [InlineData(1, "Add Ice", "加冰")]
    [InlineData(2, "Ice Shaken", "冰摇")]
    [InlineData(3, "Warm", "温热")]
    public void Each_serving_style_is_named_the_way_the_bar_counter_names_it(int finish, string en, string zh)
    {
        _tables.BartendIngredients[1] = "Whisky";
        _tables.Drinks.Add(new DrinkRow(1, "Drink", Ids(1), Ids(1), finish));

        Assert.Equal("Serve it: " + en, Lines(Guide.Bartend, 1)[1]);
        Assert.Equal("饮用方式：" + zh, Lines(Guide.Bartend, 1, isChinese: true)[1]);
    }

    [Fact]
    public void A_drink_with_no_ingredients_or_serving_style_the_guide_knows_says_so()
    {
        _tables.Drinks.Add(new DrinkRow(2, "Odd Drink", Array.Empty<int>(), Array.Empty<int>(), 9));
        _tables.Drinks.Add(new DrinkRow(3, "Unknown Mix", Ids(40), Ids(2), 9));

        Assert.Equal(new[] { "The game's data doesn't say how to get this." }, Lines(Guide.Bartend, 2));
        Assert.Equal(new[] { "Mix at a Bar Counter: #40 x2" }, Lines(Guide.Bartend, 3));
    }

    [Fact]
    public void Feed_has_no_entries_and_drinks_stay_off_the_other_tabs()
    {
        Drinks();

        var guide = GuideBuilder.Build(_tables, false);

        Assert.Empty(guide.Tab(Guide.Feed));
        Assert.Equal(new[] { 1, 25 }, guide.Tab(Guide.Bartend).Keys.OrderBy(id => id));
        Assert.Equal(new[] { Bread }, guide.Tab(Guide.Food).Keys);
    }

    private void Drinks()
    {
        _tables.BartendIngredients[1] = "Whisky";
        _tables.BartendIngredients[6] = "Yellow Wine";
        _tables.BartendIngredients[7] = "Soda Water";
        _tables.Drinks.Add(new DrinkRow(1, "Whiskey Highball", Ids(1, 7), Ids(1, 2), 1));
        _tables.Drinks.Add(new DrinkRow(25, "Warm Yellow Wine", Ids(6), Ids(3), 3));
    }

    [Fact]
    public void A_dish_recipe_with_no_name_of_its_own_is_named_by_its_dish()
    {
        _tables.Items[12291] = Item(12291, "Noodle Bowl", category: 1, inCodex: false);
        _tables.Dishes[2005] = new DishRow(2005, "", Array.Empty<int>(), Array.Empty<int>(), 12291, 0, 0);

        Assert.Equal("Noodle Bowl", GuideBuilder.Build(_tables, false).Names(Guide.Dish)[2005]);
    }

    private static RewardRow Reward(int id, int[]? items = null, int[]? packages = null, int group = 0, int[]? shownCrafts = null, int[]? unlockedCrafts = null, int[]? unlockedDishes = null, string source = "") =>
        new(id, source, items ?? Array.Empty<int>(), packages ?? Array.Empty<int>(), group, shownCrafts ?? Array.Empty<int>(), unlockedCrafts ?? Array.Empty<int>(), unlockedDishes ?? Array.Empty<int>());
}
