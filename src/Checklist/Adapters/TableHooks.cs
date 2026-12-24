using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;

namespace Checklist.Adapters;

/// <summary>
/// Says when the game has loaded its tables, switched language or loaded a save. ConfigManager.Initialize ends with
/// InitTowerWaveRewardTiers, once the tables and both languages are in. ConfigManager.ApplyLanguageKey, the one way the
/// game switches language, ends with LoadingStageMap.ClearLocalizationCache, which nothing else calls.
/// AgentManager.DeduplicateAgentSavesForLoad runs once each time a world starts, when the save is already the current one,
/// so the guide knows whether it is a Winter save before the Codex opens. All three were checked in GameAssembly.dll: no
/// relative jump or call in their first 14 bytes. Opening the Codex checks as well, so without these hooks the guide is
/// only built later. Static because a Harmony patch has nowhere else to look.
/// </summary>
internal static class TableHooks
{
    private const string Consequence = "the Codex list is read when you open the Codex instead of ahead of time";

    private static Action _changed = () => { };

    public static void Apply(PatchKit hooks, Action changed)
    {
        _changed = changed;

        hooks.Patch(typeof(TableHooks), typeof(ConfigManager), "InitTowerWaveRewardTiers", postfix: nameof(AfterChange), consequence: Consequence);
        hooks.Patch(typeof(TableHooks), typeof(LoadingStageMap), "ClearLocalizationCache", postfix: nameof(AfterChange), consequence: Consequence);
        hooks.Patch(typeof(TableHooks), typeof(AgentManager), "DeduplicateAgentSavesForLoad", postfix: nameof(AfterChange), consequence: Consequence);
    }

    private static void AfterChange() => _changed();
}
