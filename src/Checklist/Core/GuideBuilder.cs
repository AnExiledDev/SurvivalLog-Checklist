using System;
using System.Collections.Generic;
using ExiledToolkit.Kit;

namespace Checklist.Core;

/// <summary>
/// The "how to get it" lines and the name of every Codex entry, one dictionary per tab keyed by the entry's id on that
/// tab. The names are here because the game sends the Codex page an empty name for every locked entry.
/// </summary>
public sealed class Guide
{
    // The tabs, numbered by Codex category minus 1. Feed has no entries in this game version, so its tab stays empty.
    public const int TabCount = 9;

    public const int Food = 0;
    public const int Dish = 1;
    public const int Plant = 2;
    public const int Prey = 3;
    public const int Craft = 4;
    public const int Furniture = 5;
    public const int Decor = 6;
    public const int Feed = 7;
    public const int Bartend = 8;

    private readonly Dictionary<int, IReadOnlyList<string>>[] _tabs = new Dictionary<int, IReadOnlyList<string>>[TabCount];
    private readonly Dictionary<int, string>[] _names = new Dictionary<int, string>[TabCount];

    public Guide()
    {
        for (var tab = 0; tab < TabCount; tab++)
        {
            _tabs[tab] = new Dictionary<int, IReadOnlyList<string>>();
            _names[tab] = new Dictionary<int, string>();
        }
    }

    public Dictionary<int, IReadOnlyList<string>> Tab(int tab) => _tabs[tab];

    /// <summary>The name the game would show for each entry of a tab once it is unlocked.</summary>
    public Dictionary<int, string> Names(int tab) => _names[tab];

    public void Add(int tab, int id, string name, IReadOnlyList<string> lines)
    {
        _tabs[tab][id] = lines;

        if (!string.IsNullOrWhiteSpace(name)) _names[tab][id] = name;
    }
}

/// <summary>
/// Writes the guide from the tables. Every line is a way the tables give to get the thing; an entry the tables say
/// nothing about gets one line that says so.
/// </summary>
public sealed class GuideBuilder
{
    /// <summary>How many places, events or traps one line names before it says how many more there are.</summary>
    public const int MaxNames = 4;

    private const int FoodCategory = 1;
    private const int MaxCraftsNamed = 2;
    private const int MaxDishRecipes = 3;
    private const int MilestoneUnlocksDish = 1;
    private const int MilestoneUnlocksCraft = 2;

    /// <summary>Furniture Planning never sells these (the game's FurniturePlanStoryOnly); the story hands them out.</summary>
    private static readonly int[] StoryOnlyPlans = { 300, 301, 302, 431 };

    private static readonly SourceKind[] Kinds = (SourceKind[])Enum.GetValues(typeof(SourceKind));

    private readonly GameTables _tables;
    private readonly SourceIndex _sources;
    private readonly bool _isChinese;
    private readonly bool _isWinterSave;
    private readonly Dictionary<int, NameSet> _craftUnlockEvents = new();
    private readonly Dictionary<int, NameSet> _craftShowEvents = new();
    private readonly Dictionary<int, NameSet> _dishUnlockEvents = new();

    private GuideBuilder(GameTables tables, bool isChinese, bool isWinterSave)
    {
        _tables = tables;
        _isChinese = isChinese;
        _isWinterSave = isWinterSave;
        _sources = SourceIndex.Build(tables);

        var events = new SourceIndex.RewardEvents(tables);

        foreach (var reward in tables.Rewards.Values)
        {
            if (reward.UnlockedCrafts.Length + reward.ShownCrafts.Length + reward.UnlockedDishes.Length == 0) continue;

            var names = events.Of(reward);

            if (names == null) continue;

            Note(_craftUnlockEvents, reward.UnlockedCrafts, names);
            Note(_craftShowEvents, reward.ShownCrafts, names);
            Note(_dishUnlockEvents, reward.UnlockedDishes, names);
        }
    }

    /// <summary>Winter saves sell some workbench recipes in Furniture Planning; Autumn saves keep the old level rules.</summary>
    public static Guide Build(GameTables tables, bool isChinese, bool isWinterSave = false)
    {
        var builder = new GuideBuilder(tables, isChinese, isWinterSave);
        var guide = new Guide();

        builder.AddItems(guide);
        builder.AddDishes(guide);
        builder.AddPlants(guide);
        builder.AddCrafts(guide);
        builder.AddFurniture(guide);
        builder.AddDecor(guide);
        builder.AddDrinks(guide);

        return guide;
    }

    private static void Note(Dictionary<int, NameSet> byRecipe, int[] recipes, NameSet names)
    {
        foreach (var recipe in recipes)
        {
            if (!byRecipe.TryGetValue(recipe, out var known)) byRecipe[recipe] = known = new NameSet();

            known.AddAll(names);
        }
    }

    private string Say(Phrase phrase, params object[] args) => phrase.Say(_isChinese, args);

    /// <summary>"A, B, C, D and 3 more": the first few names, then how many are left.</summary>
    private string List(IReadOnlyList<string> names)
    {
        var shown = Math.Min(names.Count, MaxNames);
        var text = string.Join(Words.ListSeparator, Take(names, shown));

        return names.Count > shown ? Say(Words.More, text, names.Count - shown) : text;
    }

    private static IEnumerable<string> Take(IReadOnlyList<string> names, int count)
    {
        for (var i = 0; i < count; i++) yield return names[i];
    }

    private static IReadOnlyList<string> Finish(List<string> lines, string none)
    {
        if (lines.Count == 0) lines.Add(none);

        return lines;
    }

    private static Phrase PhraseFor(SourceKind kind) => kind switch
    {
        SourceKind.Shop => Words.Shop,
        SourceKind.Loot => Words.Loot,
        SourceKind.Ground => Words.Ground,
        SourceKind.Harvest => Words.Harvest,
        SourceKind.Trap => Words.Trap,
        SourceKind.Visitor => Words.Visitor,
        SourceKind.Cut => Words.Cut,
        SourceKind.Camp => Words.Camp,
        SourceKind.Phone => Words.Phone,
        SourceKind.Trader => Words.Trader,
        SourceKind.Event => Words.Event,
        SourceKind.Wave => Words.Wave,
        _ => Words.Aid,
    };

    /// <summary>
    /// The ways to get any of these items (the colours of one furniture package, the seeds of one plant), one line per
    /// kind of source, then the workbench recipes that make the first of them that has one.
    /// </summary>
    private void AddItemLines(List<string> lines, IReadOnlyList<int> items, NameSet? alsoSoldAt = null, SourceKind? skip = null)
    {
        foreach (var kind in Kinds)
        {
            if (kind == skip) continue;

            NameSet? all = null;

            if (kind == SourceKind.Shop && alsoSoldAt != null)
            {
                all = new NameSet();
                all.AddAll(alsoSoldAt);
            }

            foreach (var item in items)
            {
                var names = _sources.Of(item, kind);

                if (names == null) continue;

                all ??= new NameSet();
                all.AddAll(names);
            }

            if (all == null) continue;

            var phrase = PhraseFor(kind);

            if (all.Names.Count > 0) lines.Add(Say(phrase, List(all.Names)));
            else if (!phrase.En.Contains("{0}")) lines.Add(Say(phrase));
        }

        foreach (var item in items)
        {
            var crafts = _sources.CraftsMaking(item);

            if (crafts.Count == 0) continue;

            for (var i = 0; i < crafts.Count && i < MaxCraftsNamed; i++)
            {
                if (!_tables.Crafts.TryGetValue(crafts[i], out var craft)) continue;

                lines.Add(Say(Words.Craft, craft.Name));
                AddCraftGates(lines, craft);
            }

            break;
        }
    }

    private void AddItems(Guide guide)
    {
        foreach (var item in _tables.Items.Values)
        {
            if (!item.InCodex) continue;

            var isFood = item.Category == FoodCategory;
            var isPrey = item.PreyRarity > 0;

            if (!isFood && !isPrey) continue;

            var lines = new List<string>();

            AddItemLines(lines, new[] { item.Id });

            var done = Finish(lines, Say(Words.NoSource));

            if (isFood) guide.Add(Guide.Food, item.Id, item.Name, done);

            if (isPrey) guide.Add(Guide.Prey, item.Id, item.Name, done);
        }
    }

    private void AddPlants(Guide guide)
    {
        var seeds = new Dictionary<int, List<ItemRow>>();

        foreach (var item in _tables.Items.Values)
        {
            if (item.Plant <= 0 || string.IsNullOrWhiteSpace(item.Name)) continue;

            if (!seeds.TryGetValue(item.Plant, out var ofPlant)) seeds[item.Plant] = ofPlant = new List<ItemRow>();

            ofPlant.Add(item);
        }

        foreach (var plant in _tables.Plants.Values)
        {
            if (!plant.InCodex) continue;

            var lines = new List<string>();

            if (seeds.TryGetValue(plant.Id, out var ofPlant))
            {
                var names = new NameSet();
                var ids = new List<int>();

                foreach (var seed in ofPlant)
                {
                    names.Add(seed.Name);
                    ids.Add(seed.Id);
                }

                lines.Add(Say(Words.Seed, List(names.Names)));

                // A plant gives its own seeds back, which is no help to someone who has never grown it.
                AddItemLines(lines, ids, skip: SourceKind.Harvest);
            }

            guide.Add(Guide.Plant, plant.Id, plant.Name, Finish(lines, Say(Words.NoSource)));
        }
    }

    private string ItemName(int id) => _tables.Items.TryGetValue(id, out var item) && !string.IsNullOrWhiteSpace(item.Name) ? item.Name : "#" + id;

    /// <summary>"Scrap Metal x4, Wire": each material once, in the recipe's order, with how many it takes.</summary>
    private string Counted(int[] ids)
    {
        var order = new List<int>();
        var counts = new Dictionary<int, int>();

        foreach (var id in ids)
        {
            if (id <= 0) continue;

            if (counts.TryGetValue(id, out var count))
            {
                counts[id] = count + 1;
            }
            else
            {
                counts[id] = 1;
                order.Add(id);
            }
        }

        var parts = new List<string>();

        foreach (var id in order) parts.Add(counts[id] > 1 ? Say(Words.Counted, ItemName(id), counts[id]) : ItemName(id));

        return string.Join(Words.ListSeparator, parts);
    }

    private void AddCrafts(Guide guide)
    {
        foreach (var craft in _tables.Crafts.Values)
        {
            if (!craft.InCodex) continue;

            var lines = new List<string>();

            if (craft.Materials.Length > 0) lines.Add(Say(Words.Materials, Counted(craft.Materials)));

            AddCraftGates(lines, craft);
            guide.Add(Guide.Craft, craft.Id, craft.Name, Finish(lines, Say(Words.NoSource)));
        }
    }

    /// <summary>
    /// What it takes before the workbench lets the player make a recipe. The game asks, in this order: is it unlocked
    /// (an event, a card, a milestone, a level table), does a Defense level cover it, does the recipe name a Crafting
    /// level. A recipe with none of those stays locked until something unlocks it. On a Winter save a recipe with a
    /// price in Furniture Planning skips the levels and is bought there instead (IsFurniturePlanPurchaseOnly).
    /// </summary>
    private void AddCraftGates(List<string> lines, CraftRow craft)
    {
        var plan = PlanPurchase(craft.Id);

        if (plan != null) AddPlanLines(lines, plan);
        else AddLevelLines(lines, craft);

        var unlockedBy = Names(_craftUnlockEvents, craft.Id);

        if (unlockedBy != null) lines.Add(Say(Words.UnlockedByEvent, List(unlockedBy.Names)));

        AddCardsAndMilestones(lines, craft.Id, isCooking: false);
        AddBooks(lines, craft.Id, BookKind.Crafting, Words.UnlockedByBook);

        if (plan == null && craft.ShowLevel > 0 && craft.ShowLevel != craft.CraftLevel) lines.Add(Say(Words.ShownAtLevel, Words.Crafting.Pick(_isChinese), craft.ShowLevel));

        var shownBy = Names(_craftShowEvents, craft.Id);

        if (shownBy != null && unlockedBy == null) lines.Add(Say(Words.ShownByEvent, List(shownBy.Names)));
    }

    private static NameSet? Names(Dictionary<int, NameSet> byRecipe, int recipe) =>
        byRecipe.TryGetValue(recipe, out var names) && names.Names.Count > 0 ? names : null;

    /// <summary>The recipe's Furniture Planning entry when this save sells it there, null when the levels apply.</summary>
    private PlanRow? PlanPurchase(int recipe) =>
        _isWinterSave && _tables.Plan.TryGetValue(recipe, out var plan) && plan.Cost > 0 ? plan : null;

    private void AddLevelLines(List<string> lines, CraftRow craft)
    {
        foreach (var level in _tables.Levels)
        {
            if (Array.IndexOf(level.Recipes, craft.Id) >= 0) lines.Add(Say(Words.NeedsLevel, Words.SkillName(level.Skill).Pick(_isChinese), level.Level));
        }

        if (craft.CraftLevel > 0) lines.Add(Say(Words.NeedsLevel, Words.Crafting.Pick(_isChinese), craft.CraftLevel));
    }

    /// <summary>
    /// What Furniture Planning wants before it sells the recipe (the game's IsFurniturePlanBuyableNow): the price, the
    /// recipes before it in the plan, and a proficiency level for some. The few the story hands out are never sold.
    /// </summary>
    private void AddPlanLines(List<string> lines, PlanRow plan)
    {
        if (Array.IndexOf(StoryOnlyPlans, plan.Recipe) >= 0) return;

        lines.Add(Say(Words.PlanCost, plan.Cost));

        var before = new NameSet();

        foreach (var id in plan.After)
        {
            if (_tables.Crafts.TryGetValue(id, out var craft)) before.Add(craft.Name);
        }

        if (before.Names.Count > 0) lines.Add(Say(Words.PlanAfter, List(before.Names)));

        if (_tables.BuyGates.TryGetValue(plan.Recipe, out var gate)) lines.Add(Say(Words.PlanNeedsLevel, Words.SkillName(gate.Skill).Pick(_isChinese), gate.Level));
    }

    /// <summary>The recipe books of one kind that list the recipe.</summary>
    private void AddBooks(List<string> lines, int recipe, BookKind kind, Phrase phrase)
    {
        var books = new NameSet();

        foreach (var book in _tables.Books)
        {
            if (book.Kind == kind && Array.IndexOf(book.Recipes, recipe) >= 0) books.Add(ItemName(book.Item));
        }

        if (books.Names.Count > 0) lines.Add(Say(phrase, List(books.Names)));
    }

    private void AddCardsAndMilestones(List<string> lines, int recipe, bool isCooking)
    {
        var cards = new NameSet();

        foreach (var card in _tables.Cards)
        {
            if (card.IsCooking == isCooking && Array.IndexOf(card.Recipes, recipe) >= 0) cards.Add(card.Name);
        }

        if (cards.Names.Count > 0) lines.Add(Say(Words.UnlockedByCard, List(cards.Names)));

        var kind = isCooking ? MilestoneUnlocksDish : MilestoneUnlocksCraft;

        foreach (var milestone in _tables.Milestones)
        {
            if (milestone.RewardKind != kind || milestone.Reward != recipe || string.IsNullOrWhiteSpace(milestone.Name)) continue;

            var name = string.IsNullOrWhiteSpace(milestone.Goal) ? milestone.Name : Say(Words.MilestoneGoal, milestone.Name, milestone.Goal);

            lines.Add(Say(Words.UnlockedByMilestone, name));
        }
    }

    /// <summary>
    /// The Codex lists one entry per dish, under the lowest id of the recipes that make it, and cooking any of them
    /// unlocks it. So an entry gets the ingredients of its first few recipes and the lowest level any of them needs.
    /// </summary>
    private void AddDishes(Guide guide)
    {
        var byDish = new Dictionary<int, List<DishRow>>();
        var groups = new List<List<DishRow>>();
        var rows = new List<DishRow>(_tables.Dishes.Values);

        rows.Sort((a, b) => a.Id.CompareTo(b.Id));

        foreach (var row in rows)
        {
            if (row.Dish > 0 && byDish.TryGetValue(row.Dish, out var group))
            {
                group.Add(row);

                continue;
            }

            group = new List<DishRow> { row };
            groups.Add(group);

            if (row.Dish > 0) byDish[row.Dish] = group;
        }

        foreach (var group in groups)
        {
            var lines = new List<string>();
            var level = 0;

            for (var i = 0; i < group.Count; i++)
            {
                var recipe = group[i];

                if (i < MaxDishRecipes)
                {
                    var ingredients = Ingredients(recipe);

                    if (ingredients.Length > 0) lines.Add(Say(Words.Ingredients, ingredients));
                }

                if (recipe.CraftLevel > 0 && (level == 0 || recipe.CraftLevel < level)) level = recipe.CraftLevel;
            }

            if (level > 0) lines.Add(Say(Words.NeedsLevel, Words.Cooking.Pick(_isChinese), level));

            foreach (var recipe in group)
            {
                var unlockedBy = Names(_dishUnlockEvents, recipe.Id);

                if (unlockedBy != null) lines.Add(Say(Words.UnlockedByEvent, List(unlockedBy.Names)));

                AddCardsAndMilestones(lines, recipe.Id, isCooking: true);
                AddBooks(lines, recipe.Id, BookKind.Cooking, Words.UnlockedByBook);
                AddBooks(lines, recipe.Id, BookKind.ShowsCooking, Words.ShownByBook);
            }

            // The game names a dish by its recipe, or by the item it makes when the recipe has no name.
            var first = group[0];
            var name = string.IsNullOrWhiteSpace(first.Name) && first.Dish > 0 ? ItemName(first.Dish) : first.Name;

            guide.Add(Guide.Dish, first.Id, name, Finish(lines, Say(Words.NoSource)));
        }
    }

    private string Ingredients(DishRow recipe)
    {
        var parts = new List<string>();
        var items = Counted(recipe.Ingredients);

        if (items.Length > 0) parts.Add(items);

        foreach (var tag in recipe.Tags)
        {
            if (_tables.FoodTags.TryGetValue(tag, out var name) && !string.IsNullOrWhiteSpace(name)) parts.Add(Say(Words.AnyOf, name));
        }

        return string.Join(Words.ListSeparator, parts);
    }

    private void AddFurniture(Guide guide)
    {
        var packages = new Dictionary<int, List<int>>();

        foreach (var item in _tables.Items.Values)
        {
            if (item.TargetFurniture <= 0) continue;

            if (!packages.TryGetValue(item.TargetFurniture, out var ofFurniture)) packages[item.TargetFurniture] = ofFurniture = new List<int>();

            ofFurniture.Add(item.Id);
        }

        foreach (var furniture in _tables.Furniture.Values)
        {
            if (!furniture.InCodex) continue;

            var lines = new List<string>();

            if (!packages.TryGetValue(furniture.Id, out var ofFurniture)) ofFurniture = new List<int>();

            ofFurniture.Sort();
            AddItemLines(lines, ofFurniture, _sources.ShopsSelling(furniture.Id));
            guide.Add(Guide.Furniture, furniture.Id, furniture.Name, Finish(lines, Say(Words.NoSource)));
        }
    }

    private void AddDecor(Guide guide)
    {
        foreach (var style in _tables.Styles)
        {
            var lines = new List<string>();

            if (!string.IsNullOrWhiteSpace(style.SourceText)) lines.Add(style.SourceText);

            if (style.Item > 0) AddItemLines(lines, new[] { style.Item });

            guide.Add(Guide.Decor, style.Id, style.Item > 0 ? ItemName(style.Item) : "", Finish(lines, Say(Words.NoSource)));
        }
    }

    /// <summary>
    /// A drink's entry unlocks when the player mixes it at a Bar Counter. The game finds the drink by which ingredients
    /// go in, but it only counts when the amounts or the serving style are right as well, so the lines give both.
    /// </summary>
    private void AddDrinks(Guide guide)
    {
        foreach (var drink in _tables.Drinks)
        {
            var lines = new List<string>();
            var parts = Parts(drink);

            if (parts.Length > 0) lines.Add(Say(Words.Mix, parts));

            if (Words.Serving(drink.Serving) is { } serving) lines.Add(Say(Words.Serve, serving.Pick(_isChinese)));

            guide.Add(Guide.Bartend, drink.Id, drink.Name, Finish(lines, Say(Words.NoSource)));
        }
    }

    /// <summary>"Whisky, Soda Water x2": each ingredient in the recipe's order, with how many it takes.</summary>
    private string Parts(DrinkRow drink)
    {
        var parts = new List<string>();

        for (var i = 0; i < drink.Parts.Length; i++)
        {
            var id = drink.Parts[i];
            var name = _tables.BartendIngredients.TryGetValue(id, out var found) && !string.IsNullOrWhiteSpace(found) ? found : "#" + id;
            var count = i < drink.Counts.Length ? drink.Counts[i] : 1;

            parts.Add(count > 1 ? Say(Words.Counted, name, count) : name);
        }

        return string.Join(Words.ListSeparator, parts);
    }
}
