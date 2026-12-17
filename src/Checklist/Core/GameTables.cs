using System.Collections.Generic;

namespace Checklist.Core;

/// <summary>
/// A plain copy of the rows the guide is built from, with every name already in the language the game shows. The
/// plugin fills it from the game's config tables; the guide never touches the game, so it can be built on a worker.
/// </summary>
public sealed class GameTables
{
    public readonly Dictionary<int, ItemRow> Items = new();
    public readonly Dictionary<int, FurnitureRow> Furniture = new();
    public readonly Dictionary<int, PlantRow> Plants = new();
    public readonly Dictionary<int, CraftRow> Crafts = new();
    public readonly Dictionary<int, DishRow> Dishes = new();
    public readonly List<StyleRow> Styles = new();
    public readonly Dictionary<int, StockRow> Shops = new();
    public readonly Dictionary<int, StockRow> FurnitureShops = new();
    public readonly Dictionary<int, StockRow> Packages = new();
    public readonly Dictionary<int, int[]> Groups = new();
    public readonly List<PlacementRow> Placements = new();
    public readonly Dictionary<int, PlaceRow> Places = new();
    public readonly Dictionary<int, int> GroundLoot = new();
    public readonly Dictionary<int, RewardRow> Rewards = new();
    public readonly List<EventRow> Events = new();
    public readonly List<MilestoneRow> Milestones = new();
    public readonly List<TrapRow> Traps = new();
    public readonly List<VisitorRow> Visitors = new();
    public readonly List<int[]> TraderStocks = new();
    public readonly HashSet<int> PhoneShops = new();
    public readonly List<int[]> AidRewards = new();
    public readonly List<int> WaveRewards = new();
    public readonly List<CardRow> Cards = new();
    public readonly List<LevelRow> Levels = new();
    public readonly Dictionary<int, string> FoodTags = new();
    public readonly Dictionary<int, string> BartendIngredients = new();
    public readonly List<DrinkRow> Drinks = new();
    public readonly Dictionary<int, PlanRow> Plan = new();
    public readonly Dictionary<int, BuyGate> BuyGates = new();
    public readonly List<BookRow> Books = new();
}

/// <summary>An item. Plant is the plant this seed grows, TargetFurniture the furniture this package installs, CutProduct what cutting it gives; 0 for none.</summary>
public sealed record ItemRow(int Id, string Name, int Category, bool InCodex, int PreyRarity, int Plant, int TargetFurniture, int CutProduct);

/// <summary>A piece of furniture. LootGroups are the loot groups a container of this kind is filled from, one per character plus the shared one.</summary>
public sealed record FurnitureRow(int Id, string Name, bool InCodex, int[] LootGroups);

public sealed record PlantRow(int Id, string Name, bool InCodex, int[] Yields);

/// <summary>A workbench recipe. ShowLevel and CraftLevel are Crafting proficiency levels, 0 for none.</summary>
public sealed record CraftRow(int Id, string Name, bool InCodex, int[] Materials, int[] Products, int ShowLevel, int CraftLevel);

/// <summary>A cooking recipe. Dish is the item the Codex lists it under (its normal-quality result), 0 for none.</summary>
public sealed record DishRow(int Id, string Name, int[] Tags, int[] Ingredients, int Dish, int ShowLevel, int CraftLevel);

/// <summary>A wallpaper or flooring style, with the line the game has on where it comes from.</summary>
public sealed record StyleRow(int Id, int Item, string SourceText);

/// <summary>A shop's, furniture shop's or package's contents: fixed ids plus loot groups it draws from.</summary>
public sealed record StockRow(int Id, int[] Fixed, int[] Groups);

/// <summary>One piece of furniture placed at a place, with the shop it runs and the items put in it.</summary>
public sealed record PlacementRow(int Furniture, int Place, int Shop, int FurnitureShop, int Package, int[] Items);

/// <summary>A map point. Kind: 1 before the disaster, 2 an exploration location, 3 a trade camp, 0 a room of another place.</summary>
public sealed record PlaceRow(int Id, string Name, int Kind, int Type, int Parent, int CampShop, int[] GroundLoot);

public sealed record RewardRow(int Id, string Source, int[] Items, int[] Packages, int Group, int[] ShownCrafts, int[] UnlockedCrafts, int[] UnlockedDishes);

public sealed record EventRow(int Id, string Name, int[] Rewards);

/// <summary>A Codex milestone. RewardKind 1 unlocks cooking recipe Reward, 2 unlocks workbench recipe Reward.</summary>
public sealed record MilestoneRow(int Id, string Name, string Goal, int RewardKind, int Reward);

public sealed record TrapRow(int Id, string Name, int[] Prey);

/// <summary>An animal that runs around at home, on trips and in some places before the disaster; catching it counts as its prey item.</summary>
public sealed record VisitorRow(string Name, int Prey);

/// <summary>
/// A drink recipe for the Bar Counter. Parts are ingredient ids and Counts how many of each, in the same order. Serving
/// is the recipe's Finish value: 0 Neat, 1 Add Ice, 2 Ice Shaken, 3 Warm.
/// </summary>
public sealed record DrinkRow(int Id, string Name, int[] Parts, int[] Counts, int Serving);

/// <summary>A Survival Planning card that unlocks recipes: workbench ones, or cooking ones when IsCooking.</summary>
public sealed record CardRow(string Name, bool IsCooking, int[] Recipes);

/// <summary>Workbench recipes a proficiency level unlocks.</summary>
public sealed record LevelRow(Skill Skill, int Level, int[] Recipes);

public enum Skill
{
    Crafting = 1,
    Planting = 2,
    Cooking = 3,
    Trapping = 4,
    Defense = 6,
}

/// <summary>
/// A workbench recipe in Furniture Planning. Cost is its price in Survival Points, 0 when it is not bought there, and
/// After the plan entries that must be bought first.
/// </summary>
public sealed record PlanRow(int Recipe, int Cost, int[] After);

/// <summary>The proficiency level Furniture Planning wants before it sells a recipe.</summary>
public sealed record BuyGate(Skill Skill, int Level);

/// <summary>A book that unlocks recipes when read.</summary>
public sealed record BookRow(int Item, BookKind Kind, int[] Recipes);

public enum BookKind
{
    /// <summary>Unlocks workbench recipes.</summary>
    Crafting,

    /// <summary>Unlocks cooking recipes.</summary>
    Cooking,

    /// <summary>Makes cooking recipes show up without unlocking them.</summary>
    ShowsCooking,
}
