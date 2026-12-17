using System.Text.Json;
using Checklist.Core;

namespace Checklist.Tests;

/// <summary>
/// The tables as Data Dump wrote them for the game build the mods compile against (game-ref/BepInEx/data-dump),
/// loaded the way the plugin copies them from the running game, with English names.
/// </summary>
internal static class DumpTables
{
    private static readonly Lazy<GameTables?> Loaded = new(Load);

    /// <summary>Null when the dump is not on this machine; the tests that need it then pass without checking anything.</summary>
    public static GameTables? Tables => Loaded.Value;

    private static string? Folder()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "game-ref", "BepInEx", "data-dump");

            if (File.Exists(Path.Combine(candidate, "Config_Item.jsonl"))) return candidate;
        }

        return null;
    }

    private static GameTables? Load()
    {
        var folder = Folder();

        if (folder == null) return null;

        var text = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(folder, "lang-en.json"))) ?? new();
        var tables = new GameTables();

        string Name(JsonElement row, string field) =>
            row.TryGetProperty(field, out var key) && key.ValueKind == JsonValueKind.String && text.TryGetValue(key.GetString() ?? "", out var found) ? found : "";

        IEnumerable<JsonElement> Rows(string table)
        {
            foreach (var line in File.ReadLines(Path.Combine(folder, "Config_" + table + ".jsonl")))
            {
                if (line.Length > 0) yield return JsonDocument.Parse(line).RootElement;
            }
        }

        foreach (var r in Rows("Item"))
            tables.Items[Int(r, "ID")] = new ItemRow(Int(r, "ID"), Name(r, "ItemName"), Int(r, "Category"), Bool(r, "InCodex"), Int(r, "Prey_Rarity"), Int(r, "Plant"), Int(r, "TargetFurnitureID"), Int(r, "CutProductId"));

        foreach (var r in Rows("Furniture"))
            tables.Furniture[Int(r, "ID")] = new FurnitureRow(Int(r, "ID"), Name(r, "Name"), Bool(r, "InCodex"),
                new[] { Int(r, "LootRandomGroupId"), Int(r, "LootRandomGroupId_P1"), Int(r, "LootRandomGroupId_P2"), Int(r, "LootRandomGroupId_P3"), Int(r, "LootRandomGroupId_P4") });

        foreach (var r in Rows("Plant"))
            tables.Plants[Int(r, "ID")] = new PlantRow(Int(r, "ID"), Name(r, "Name"), Bool(r, "InCodex"), Join(Ints(r, "Gain"), Ints(r, "Perfect_Gain"), Ints(r, "Gain_Seed")));

        foreach (var r in Rows("ProductionList"))
            tables.Crafts[Int(r, "ID")] = new CraftRow(Int(r, "ID"), Name(r, "ShopName"), Bool(r, "InCodex"), Ints(r, "MaterialList"), Join(Ints(r, "ProductID"), Ints(r, "perfect_item_id")), Int(r, "show_level"), Int(r, "craft_level"));

        foreach (var r in Rows("CookingRecipe"))
            tables.Dishes[Int(r, "ID")] = new DishRow(Int(r, "ID"), Name(r, "RecipeName"), Ints(r, "TagCombo"), Ints(r, "SpecificItems"), Int(r, "NormalItemID"), Int(r, "show_level"), Int(r, "craft_level"));

        foreach (var r in Rows("RenovationStyle")) tables.Styles.Add(new StyleRow(Int(r, "ID"), Int(r, "ItemId"), Name(r, "SourceText")));

        foreach (var r in Rows("Shop")) tables.Shops[Int(r, "ID")] = new StockRow(Int(r, "ID"), Ints(r, "ItemIdList"), Ints(r, "RandomID"));

        foreach (var r in Rows("ShopFurniture")) tables.FurnitureShops[Int(r, "ID")] = new StockRow(Int(r, "ID"), Ints(r, "ItemIdList"), Ints(r, "RandomID"));

        foreach (var r in Rows("Package")) tables.Packages[Int(r, "ID")] = new StockRow(Int(r, "ID"), Ints(r, "ItemIdList"), Ints(r, "RandomID"));

        foreach (var r in Rows("RandomGroup")) tables.Groups[Int(r, "ID")] = Ints(r, "IdList");

        foreach (var r in Rows("GuidanceFurniture"))
            tables.Placements.Add(new PlacementRow(Int(r, "FurnitureId"), Int(r, "MapPointID"), Int(r, "ShopID"), Int(r, "BuildShopID"), Int(r, "PackageID"),
                Join(Ints(r, "ItemIdList"), Ints(r, "ItemIdList_P1"), Ints(r, "ItemIdList_P2"), Ints(r, "ItemIdList_P3"), Ints(r, "ItemIdList_P4"))));

        foreach (var r in Rows("MapPoint"))
            tables.Places[Int(r, "ID")] = new PlaceRow(Int(r, "ID"), Name(r, "Name"), Int(r, "PointCategory"), Int(r, "Type"), Int(r, "ChapterID"), Int(r, "ShelfShopId"), Ints(r, "GroundLootAnchors"));

        foreach (var r in Rows("GroundLoot")) tables.GroundLoot[Int(r, "ID")] = Int(r, "RandomGroupId");

        foreach (var r in Rows("RewardSet"))
            tables.Rewards[Int(r, "ID")] = new RewardRow(Int(r, "ID"), r.GetProperty("Source").GetString() ?? "", Ints(r, "ItemChange"), Ints(r, "ItemPackage"), Int(r, "RandomGroupId"),
                Ints(r, "ShowProductionList"), Ints(r, "UnlockProductionCraft"), Ints(r, "UnlockCookingCraft"));

        foreach (var r in Rows("Event"))
            tables.Events.Add(new EventRow(Int(r, "ID"), Name(r, "Name"), new[] { Int(r, "StartRewardSetId"), Int(r, "RewardSetId"), Int(r, "ExpiredRewardSetId") }));

        foreach (var r in Rows("CodexMilestone")) tables.Milestones.Add(new MilestoneRow(Int(r, "ID"), Name(r, "Name"), Name(r, "Des"), Int(r, "RewardType"), Int(r, "RewardId")));

        foreach (var r in Rows("Trap")) tables.Traps.Add(new TrapRow(Int(r, "ID"), Name(r, "Name"), Ints(r, "Prey_Id")));

        foreach (var r in Rows("SceneRat")) tables.Visitors.Add(new VisitorRow(Name(r, "SceneRatName"), Int(r, "PreyItemId")));

        foreach (var r in Rows("StrangerStock")) tables.TraderStocks.Add(Ints(r, "ItemIdList"));

        foreach (var r in Rows("SMS"))
        {
            if (Int(r, "ShelfShopId") > 0) tables.PhoneShops.Add(Int(r, "ShelfShopId"));
        }

        foreach (var r in Rows("AidCommission")) tables.AidRewards.Add(Ints(r, "RewardItemIds"));

        foreach (var r in Rows("TowerWaveReward")) tables.WaveRewards.Add(Int(r, "RewardSetId"));

        foreach (var r in Rows("EndlessTier")) tables.WaveRewards.AddRange(Ints(r, "WaveRewardSetIds"));

        foreach (var r in Rows("FoodType")) tables.FoodTags[Int(r, "ID")] = Name(r, "Name");

        foreach (var r in Rows("BartendIngredient")) tables.BartendIngredients[Int(r, "ID")] = Name(r, "Name");

        foreach (var r in Rows("BartendRecipe")) tables.Drinks.Add(new DrinkRow(Int(r, "ID"), Name(r, "Name"), Ints(r, "PartIds"), Ints(r, "PartCounts"), Int(r, "Finish")));

        AddCards(tables, Rows, Name);

        foreach (var r in Rows("TrapLv")) tables.Levels.Add(new LevelRow(Skill.Trapping, Int(r, "Lv"), Ints(r, "unlock_recipes")));

        foreach (var r in Rows("PlantLv")) tables.Levels.Add(new LevelRow(Skill.Planting, Int(r, "Lv"), Ints(r, "unlock_recipes")));

        foreach (var r in Rows("DefenseLv")) tables.Levels.Add(new LevelRow(Skill.Defense, Int(r, "Lv"), Ints(r, "unlock_recipes")));

        foreach (var r in Rows("FurniturePlan"))
        {
            if (Int(r, "Kind") == 0) tables.Plan[Int(r, "ID")] = new PlanRow(Int(r, "ID"), Int(r, "Cost"), Ints(r, "PreId"));
        }

        foreach (var r in Rows("GlobalSetting"))
        {
            if (r.GetProperty("ID").GetString() != PlanBuyGates.SettingKey) continue;

            foreach (var (recipe, gate) in PlanBuyGates.Read(r.GetProperty("Params3").GetString())) tables.BuyGates[recipe] = gate;
        }

        AddBooks(tables, Rows);

        return tables;
    }

    /// <summary>Item, then its UseAction's action, then that action's effect, as the game's GetUnlockBookEffect follows them.</summary>
    private static void AddBooks(GameTables tables, Func<string, IEnumerable<JsonElement>> rows)
    {
        var effectOfAction = new Dictionary<int, int>();
        var effects = new Dictionary<int, JsonElement>();

        foreach (var r in rows("Action")) effectOfAction[Int(r, "ID")] = Int(r, "EffectConfigID");

        foreach (var r in rows("Effect"))
        {
            if (r.GetProperty("ConfigName").GetString() == BookUnlock.EffectName) effects[Int(r, "ID")] = r;
        }

        foreach (var r in rows("Item"))
        {
            if (!effectOfAction.TryGetValue(Int(r, "UseAction"), out var effect) || !effects.TryGetValue(effect, out var row)) continue;

            var book = BookUnlock.Read(Int(r, "ID"), row.GetProperty("StrValue0").GetString(), row.GetProperty("StrValue1").GetString());

            if (book != null) tables.Books.Add(book);
        }
    }

    private static void AddCards(GameTables tables, Func<string, IEnumerable<JsonElement>> rows, Func<JsonElement, string, string> name)
    {
        var effectOfBuff = new Dictionary<int, int>();
        var effects = new Dictionary<int, JsonElement>();

        foreach (var r in rows("Buff")) effectOfBuff[Int(r, "ID")] = Int(r, "EffectConfigId");

        foreach (var r in rows("Effect"))
        {
            if (r.GetProperty("ConfigName").GetString() == CardUnlock.EffectName) effects[Int(r, "ID")] = r;
        }

        foreach (var r in rows("Talent"))
        {
            if (!effectOfBuff.TryGetValue(Int(r, "BuffID"), out var effect) || !effects.TryGetValue(effect, out var row)) continue;

            var card = CardUnlock.Read(name(r, "Name"), row.GetProperty("StrValue0").GetString(), row.GetProperty("StrValue1").GetString());

            if (card != null) tables.Cards.Add(card);
        }
    }

    private static int Int(JsonElement row, string field) =>
        row.TryGetProperty(field, out var value) && value.ValueKind == JsonValueKind.Number ? (int)value.GetDouble() : 0;

    private static bool Bool(JsonElement row, string field) => row.TryGetProperty(field, out var value) && value.ValueKind == JsonValueKind.True;

    private static int[] Ints(JsonElement row, string field)
    {
        if (!row.TryGetProperty(field, out var value) || value.ValueKind != JsonValueKind.Array) return Array.Empty<int>();

        var list = new List<int>();

        foreach (var entry in value.EnumerateArray())
        {
            if (entry.ValueKind == JsonValueKind.Number) list.Add((int)entry.GetDouble());
        }

        return list.ToArray();
    }

    private static int[] Join(params int[][] lists) => lists.SelectMany(list => list).ToArray();
}
