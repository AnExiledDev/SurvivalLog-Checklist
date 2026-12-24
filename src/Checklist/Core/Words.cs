using ExiledToolkit.Kit;

namespace Checklist.Core;

/// <summary>Every word the mod shows, in English and Chinese. {0} is the list or name the line is about.</summary>
public static class Words
{
    public const string ListSeparator = ", ";

    /// <summary>
    /// Changes whenever the words do. The Toolkit's Language setting can switch the mods to a language the game does not
    /// have, such as French. The game's key stays the same then, so one of the words is part of this one.
    /// </summary>
    public static string LanguageKey(string gameLanguage, bool isChinese) => gameLanguage + "|" + Title.Pick(isChinese);

    public static readonly Phrase Title = new("How to get it", "获取方式");
    public static readonly Phrase FieldGuideLink = new("Open in Field Guide", "在野外指南中打开");
    public static readonly Phrase NoSource = new("The game's data doesn't say how to get this.", "游戏数据里没有写明怎么获得它。");
    public static readonly Phrase More = new("{0} and {1} more", "{0} 等，另有 {1} 个");

    public static readonly Phrase Shop = new("Buy before the disaster: {0}", "灾前购买：{0}");
    public static readonly Phrase Loot = new("Search containers: {0}", "搜索容器：{0}");
    public static readonly Phrase Ground = new("Pick up off the ground: {0}", "地面拾取：{0}");
    public static readonly Phrase Camp = new("Trade at a camp: {0}", "营地交易：{0}");
    public static readonly Phrase Phone = new("Trade with a phone contact", "与手机联系人交易");
    public static readonly Phrase Trader = new("Trade with a stranger", "与陌生人交易");
    public static readonly Phrase Event = new("Event reward: {0}", "事件奖励：{0}");
    public static readonly Phrase Wave = new("Reward for driving off a zombie wave", "击退尸潮的奖励");
    public static readonly Phrase Aid = new("Reward for an Aid Platform commission", "救助平台委托的奖励");
    public static readonly Phrase Harvest = new("Harvest: {0}", "收获：{0}");
    public static readonly Phrase Trap = new("Catch with a trap: {0}", "陷阱捕获：{0}");
    public static readonly Phrase Visitor = new("Catch one running around: {0}", "抓住跑来跑去的动物：{0}");
    public static readonly Phrase Cut = new("Cut up: {0}", "切开：{0}");
    public static readonly Phrase Craft = new("Craft at a workbench: {0}", "在工作台制造：{0}");
    public static readonly Phrase Mix = new("Mix at a Bar Counter: {0}", "在调酒台调制：{0}");
    public static readonly Phrase Serve = new("Serve it: {0}", "饮用方式：{0}");

    public static readonly Phrase Seed = new("Grow it from: {0}", "用种子种植：{0}");
    public static readonly Phrase Materials = new("Materials: {0}", "材料：{0}");
    public static readonly Phrase Ingredients = new("Cook with: {0}", "烹饪食材：{0}");
    public static readonly Phrase AnyOf = new("any {0}", "任意{0}");
    public static readonly Phrase Counted = new("{0} x{1}", "{0} x{1}");

    public static readonly Phrase NeedsLevel = new("Needs {0} proficiency Lv{1}", "需要{0}熟练度 Lv{1}");
    public static readonly Phrase ShownAtLevel = new("The recipe shows up at {0} proficiency Lv{1}", "{0}熟练度 Lv{1} 时配方出现");
    public static readonly Phrase UnlockedByEvent = new("Recipe unlocked by the event: {0}", "事件解锁配方：{0}");
    public static readonly Phrase ShownByEvent = new("The recipe shows up after the event: {0}", "事件过后配方出现：{0}");
    public static readonly Phrase UnlockedByCard = new("Recipe unlocked by the Survival Planning card: {0}", "生存规划卡解锁配方：{0}");
    public static readonly Phrase UnlockedByMilestone = new("Recipe unlocked by the Codex milestone: {0}", "图鉴里程碑解锁配方：{0}");
    public static readonly Phrase MilestoneGoal = new("{0} ({1})", "{0}（{1}）");
    public static readonly Phrase UnlockedByBook = new("Recipe unlocked by reading: {0}", "阅读解锁配方：{0}");
    public static readonly Phrase ShownByBook = new("The recipe shows up after reading: {0}", "阅读后配方出现：{0}");
    public static readonly Phrase PlanCost = new("Buy the recipe in Furniture Planning for {0} Survival Points", "在家具规划花 {0} 生存点购买配方");
    public static readonly Phrase PlanAfter = new("Get these recipes first: {0}", "先获得这些配方：{0}");
    public static readonly Phrase PlanNeedsLevel = new("Furniture Planning sells it from {0} proficiency Lv{1}", "{0}熟练度 Lv{1} 起可在家具规划购买");

    public static readonly Phrase Crafting = new("Crafting", "制造");
    public static readonly Phrase Planting = new("Planting", "种植");
    public static readonly Phrase Cooking = new("Cooking", "烹饪");
    public static readonly Phrase Trapping = new("Trapping", "陷阱");
    public static readonly Phrase Defense = new("Defense", "防御");

    // The serving styles, named the way the Bar Counter names them.
    public static readonly Phrase Neat = new("Neat", "直饮");
    public static readonly Phrase AddIce = new("Add Ice", "加冰");
    public static readonly Phrase IceShaken = new("Ice Shaken", "冰摇");
    public static readonly Phrase Warm = new("Warm", "温热");

    /// <summary>A drink's serving style from its recipe's Finish value, or null for a value the game doesn't have.</summary>
    public static Phrase? Serving(int finish) => finish switch
    {
        0 => Neat,
        1 => AddIce,
        2 => IceShaken,
        3 => Warm,
        _ => null,
    };

    public static Phrase SkillName(Skill skill) => skill switch
    {
        Skill.Planting => Planting,
        Skill.Cooking => Cooking,
        Skill.Trapping => Trapping,
        Skill.Defense => Defense,
        _ => Crafting,
    };
}
