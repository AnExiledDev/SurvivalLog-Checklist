using System;
using System.Collections.Generic;
using Checklist.Core;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameList = Il2CppSystem.Collections.Generic.List<int>;

namespace Checklist.Adapters;

/// <summary>
/// Copies the rows the guide is built from out of the game's config tables, a row per step, so the copy can be spread
/// over frames. Names are read in the language asked for, from that language's own map: the map the game reads for
/// the language it shows can still hold Chinese when the tables are first loaded, before an English setting is
/// applied, and nothing would read the names again. Nothing here changes the game.
/// </summary>
internal static class TableCopy
{
    /// <summary>True once the game has loaded the tables the copy starts from.</summary>
    public static bool IsLoaded(ConfigManager config) =>
        config._Config_Item_Dict is { Count: > 0 } && config._Config_Furniture_Dict is { Count: > 0 } && config._Config_ProductionList_Dict is { Count: > 0 };

    /// <summary>
    /// The game's text map for the language, or zero while it is not loaded. The game loads the English and Chinese maps
    /// some time after the tables, and a name read before its map is there falls back to the Chinese name in the row.
    /// </summary>
    public static IntPtr LanguageMap(ConfigManager config, bool isChinese)
    {
        var cache = config._customCache_k__BackingField;
        var map = isChinese ? cache?._ChineseLanguageMap_k__BackingField : cache?._EnglishLanguageMap_k__BackingField;

        return map is { Count: > 0 } ? map.Pointer : IntPtr.Zero;
    }

    /// <summary>Each step copies one row and yields true; the walk ends when every table is copied.</summary>
    public static IEnumerable<bool> Steps(ConfigManager config, GameTables tables, bool isChinese)
    {
        var language = isChinese ? LanguageType.Chinese : LanguageType.English;

        string Text(string? key) => GameNames.Translate(config, key, language) ?? "";

        string ItemName(Config_Item row) =>
            GameNames.Translate(config, row._ItemName_k__BackingField, language) ?? GameNames.NonEmpty(row._ItemName_Local_k__BackingField) ?? GameNames.NonEmpty(row._ItemName_k__BackingField) ?? "";

        if (config._Config_Item_Dict is { } items)
        {
            foreach (var row in items.Values)
            {
                tables.Items[row.ID] = new ItemRow(row.ID, ItemName(row), row.Category, row.InCodex, row.Prey_Rarity, row.Plant, row.TargetFurnitureID, row.CutProductId);

                yield return true;
            }
        }

        if (config._Config_Furniture_Dict is { } furniture)
        {
            foreach (var row in furniture.Values)
            {
                tables.Furniture[row.ID] = new FurnitureRow(row.ID, Text(row.Name), row.InCodex,
                    new[] { row.LootRandomGroupId, row.LootRandomGroupId_P1, row.LootRandomGroupId_P2, row.LootRandomGroupId_P3, row.LootRandomGroupId_P4 });

                yield return true;
            }
        }

        if (config._Config_Plant_Dict is { } plants)
        {
            foreach (var row in plants.Values)
            {
                tables.Plants[row.ID] = new PlantRow(row.ID, Text(row.Name), row.InCodex, Join(row.Gain, row.Perfect_Gain, row.Gain_Seed));

                yield return true;
            }
        }

        if (config._Config_ProductionList_Dict is { } crafts)
        {
            foreach (var row in crafts.Values)
            {
                tables.Crafts[row.ID] = new CraftRow(row.ID, Text(row.ShopName), row.InCodex, Ints(row.MaterialList), Join(row.ProductID, row.perfect_item_id), row.show_level, row.craft_level);

                yield return true;
            }
        }

        if (config._Config_CookingRecipe_Dict is { } dishes)
        {
            foreach (var row in dishes.Values)
            {
                tables.Dishes[row.ID] = new DishRow(row.ID, Text(row.RecipeName), Ints(row.TagCombo), Ints(row.SpecificItems), row.NormalItemID, row.show_level, row.craft_level);

                yield return true;
            }
        }

        if (config._Config_RenovationStyle_Dict is { } styles)
        {
            foreach (var row in styles.Values)
            {
                tables.Styles.Add(new StyleRow(row.ID, row.ItemId, Text(row.SourceText)));

                yield return true;
            }
        }

        if (config._Config_Shop_Dict is { } shops)
        {
            foreach (var row in shops.Values)
            {
                tables.Shops[row.ID] = new StockRow(row.ID, Ints(row.ItemIdList), Ints(row.RandomID));

                yield return true;
            }
        }

        if (config._Config_ShopFurniture_Dict is { } furnitureShops)
        {
            foreach (var row in furnitureShops.Values)
            {
                tables.FurnitureShops[row.ID] = new StockRow(row.ID, Ints(row.ItemIdList), Ints(row.RandomID));

                yield return true;
            }
        }

        if (config._Config_Package_Dict is { } packages)
        {
            foreach (var row in packages.Values)
            {
                tables.Packages[row.ID] = new StockRow(row.ID, Ints(row.ItemIdList), Ints(row.RandomID));

                yield return true;
            }
        }

        if (config._Config_RandomGroup_Dict is { } groups)
        {
            foreach (var row in groups.Values)
            {
                tables.Groups[row.ID] = Ints(row.IdList);

                yield return true;
            }
        }

        if (config._Config_GuidanceFurniture_Dict is { } placements)
        {
            foreach (var row in placements.Values)
            {
                tables.Placements.Add(new PlacementRow(row.FurnitureId, row.MapPointID, row.ShopID, row.BuildShopID, row.PackageID,
                    Join(row.ItemIdList, row.ItemIdList_P1, row.ItemIdList_P2, row.ItemIdList_P3, row.ItemIdList_P4)));

                yield return true;
            }
        }

        if (config._Config_MapPoint_Dict is { } places)
        {
            foreach (var row in places.Values)
            {
                tables.Places[row.ID] = new PlaceRow(row.ID, Text(row.Name), row.PointCategory, row.Type, row.ChapterID, row.ShelfShopId, Ints(row.GroundLootAnchors));

                yield return true;
            }
        }

        if (config._Config_GroundLoot_Dict is { } groundLoot)
        {
            foreach (var row in groundLoot.Values)
            {
                tables.GroundLoot[row.ID] = row.RandomGroupId;

                yield return true;
            }
        }

        if (config._Config_RewardSet_Dict is { } rewards)
        {
            foreach (var row in rewards.Values)
            {
                tables.Rewards[row.ID] = new RewardRow(row.ID, row.Source ?? "", Ints(row.ItemChange), Ints(row.ItemPackage), row.RandomGroupId,
                    Ints(row.ShowProductionList), Ints(row.UnlockProductionCraft), Ints(row.UnlockCookingCraft));

                yield return true;
            }
        }

        if (config._Config_Event_Dict is { } events)
        {
            foreach (var row in events.Values)
            {
                // Most events hand out nothing; their names are never shown, so they are not looked up.
                var hasReward = row.StartRewardSetId > 0 || row.RewardSetId > 0 || row.ExpiredRewardSetId > 0;

                tables.Events.Add(new EventRow(row.ID, Text(row.Name), hasReward ? new[] { row.StartRewardSetId, row.RewardSetId, row.ExpiredRewardSetId } : Array.Empty<int>()));

                yield return true;
            }
        }

        if (config._Config_CodexMilestone_Dict is { } milestones)
        {
            foreach (var row in milestones.Values)
            {
                tables.Milestones.Add(new MilestoneRow(row.ID, Text(row.Name), Text(row.Des), row.RewardType, row.RewardId));

                yield return true;
            }
        }

        if (config._Config_Trap_Dict is { } traps)
        {
            foreach (var row in traps.Values)
            {
                tables.Traps.Add(new TrapRow(row.ID, Text(row.Name), Ints(row.Prey_Id)));

                yield return true;
            }
        }

        if (config._Config_SceneRat_Dict is { } visitors)
        {
            foreach (var row in visitors.Values)
            {
                tables.Visitors.Add(new VisitorRow(Text(row.SceneRatName), row.PreyItemId));

                yield return true;
            }
        }

        if (config._Config_StrangerStock_Dict is { } traderStocks)
        {
            foreach (var row in traderStocks.Values)
            {
                tables.TraderStocks.Add(Ints(row.ItemIdList));

                yield return true;
            }
        }

        if (config._Config_SMS_Dict is { } texts)
        {
            foreach (var row in texts.Values)
            {
                if (row.ShelfShopId > 0) tables.PhoneShops.Add(row.ShelfShopId);

                yield return true;
            }
        }

        if (config._Config_AidCommission_Dict is { } commissions)
        {
            foreach (var row in commissions.Values)
            {
                tables.AidRewards.Add(Ints(row.RewardItemIds));

                yield return true;
            }
        }

        if (config._Config_TowerWaveReward_Dict is { } waveRewards)
        {
            foreach (var row in waveRewards.Values)
            {
                tables.WaveRewards.Add(row.RewardSetId);

                yield return true;
            }
        }

        if (config._Config_EndlessTier_Dict is { } tiers)
        {
            foreach (var row in tiers.Values)
            {
                tables.WaveRewards.AddRange(Ints(row.WaveRewardSetIds));

                yield return true;
            }
        }

        if (config._Config_FoodType_Dict is { } foodTags)
        {
            foreach (var row in foodTags.Values)
            {
                tables.FoodTags[row.ID] = Text(row.Name);

                yield return true;
            }
        }

        if (config._Config_BartendIngredient_Dict is { } ingredients)
        {
            foreach (var row in ingredients.Values)
            {
                tables.BartendIngredients[row.ID] = Text(row.Name);

                yield return true;
            }
        }

        if (config._Config_BartendRecipe_Dict is { } drinks)
        {
            foreach (var row in drinks.Values)
            {
                tables.Drinks.Add(new DrinkRow(row.ID, Text(row.Name), Ints(row.PartIds), Ints(row.PartCounts), row.Finish));

                yield return true;
            }
        }

        if (config._Config_Talent_Dict is { } cards && config._Config_Buff_Dict is { } buffs && config._Config_Effect_Dict is { } effects)
        {
            foreach (var row in cards.Values)
            {
                if (buffs.TryGetValue(row.BuffID, out var buff) && buff != null && effects.TryGetValue(buff.EffectConfigId, out var effect) && effect != null &&
                    effect.ConfigName == CardUnlock.EffectName)
                {
                    var card = CardUnlock.Read(Text(row.Name), effect.StrValue0, effect.StrValue1);

                    if (card != null) tables.Cards.Add(card);
                }

                yield return true;
            }
        }

        if (config._Config_TrapLv_Dict is { } trapLevels)
        {
            foreach (var row in trapLevels.Values) tables.Levels.Add(new LevelRow(Skill.Trapping, row.Lv, Ints(row.unlock_recipes)));

            yield return true;
        }

        if (config._Config_PlantLv_Dict is { } plantLevels)
        {
            foreach (var row in plantLevels.Values) tables.Levels.Add(new LevelRow(Skill.Planting, row.Lv, Ints(row.unlock_recipes)));

            yield return true;
        }

        if (config._Config_DefenseLv_Dict is { } defenseLevels)
        {
            foreach (var row in defenseLevels.Values) tables.Levels.Add(new LevelRow(Skill.Defense, row.Lv, Ints(row.unlock_recipes)));

            yield return true;
        }
    }

    private static int[] Ints(GameList? list)
    {
        if (list == null || list.Count == 0) return Array.Empty<int>();

        var copy = new int[list.Count];

        for (var i = 0; i < copy.Length; i++) copy[i] = list[i];

        return copy;
    }

    private static int[] Join(params GameList?[] lists)
    {
        var total = 0;

        foreach (var list in lists) total += list?.Count ?? 0;

        if (total == 0) return Array.Empty<int>();

        var copy = new int[total];
        var at = 0;

        foreach (var list in lists)
        {
            if (list == null) continue;

            for (var i = 0; i < list.Count; i++) copy[at++] = list[i];
        }

        return copy;
    }
}
