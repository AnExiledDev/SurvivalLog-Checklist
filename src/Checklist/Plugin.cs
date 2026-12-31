using BepInEx;
using BepInEx.Unity.IL2CPP;
using Checklist.Adapters;
using Checklist.Core;
using ExiledToolkit;
using ExiledToolkit.Game;
using ExiledToolkit.Kit;
using ExiledToolkit.Web;
using HarmonyLib;

namespace Checklist;

[BepInPlugin(Guid, "Checklist", Version)]
[BepInDependency(ExiledToolkit.Plugin.Guid, ">=0.19.0")]
public sealed class Plugin : BasePlugin
{
    private const string Guid = "com.dev.survivallog.checklist";
    private const string Version = "0.1.7";
    private const string Section = "Codex";

    /// <summary>Lines add up over many sessions, so past 1 MB the file is moved aside and started again.</summary>
    private const long MaxLogBytes = 1024 * 1024;

    public override void Load()
    {
        var log = new ModLog(Log, "checklist.log") { MaxFileBytes = MaxLogBytes };

        log.Write($"===== Checklist {Version} started");

        var showNames = Config.Bind(Section, "ShowLockedNames", Settings.Default.ShowNames,
            "Show the real name of every locked entry in the Survival Codex instead of ???.\n" +
            "把生存图鉴里未解锁条目的「???」换成它真正的名字。");
        var showIcons = Config.Bind(Section, "ShowLockedIcons", Settings.Default.ShowIcons,
            "Show the real icon of every locked entry in the Survival Codex instead of a black silhouette. Locked entries stay dimmed, so you can still tell them from unlocked ones.\n" +
            "把生存图鉴里未解锁条目的黑色剪影换成它真正的图标。未解锁的条目仍然偏暗，方便和已解锁的区分。");
        var showHowTo = Config.Bind(Section, "ShowHowToGet", Settings.Default.ShowHowTo,
            "When you click a locked entry in the Survival Codex, list how to get it under the game's hint: where it is sold or found, which events, traps or plants give it, and what its recipe needs. The list is read from the game's data while the game runs.\n" +
            "点击生存图鉴里未解锁的条目时，在游戏的提示下面列出获取方式：在哪里能买到或找到，哪些事件、陷阱或植物会给，配方需要什么。这些内容在游戏运行时从游戏数据里读取。");

        var page = new WebPage(typeof(Plugin).Assembly, "Checklist.page.js", "window.__slchecklist", PageCommand.Prefix + "noscript", log.Write);
        var session = new ChecklistSession(page, PageInbox.Listen(PageCommand.Prefix), log.Write);

        TableHooks.Apply(new PatchKit(new Harmony(Guid), log.Write), session.GameChanged);
        LiveSettings.Watch(() => session.Use(new Settings(showNames.Value, showIcons.Value, showHowTo.Value)), showNames, showIcons, showHowTo);

        ChecklistTicker.Session = session;
        ChecklistTicker.Log = log.Write;
        AddComponent<ChecklistTicker>();
    }
}
