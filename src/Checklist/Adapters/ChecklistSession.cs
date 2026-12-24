using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Checklist.Core;
using ExiledToolkit.Game;
using ExiledToolkit.Kit;
using ExiledToolkit.Web;
using GameCore.HotUpdate;

namespace Checklist.Adapters;

/// <summary>
/// Keeps the Codex page told what is on, and builds the guide (the "how to get it" lines and the names of locked
/// entries) when either of those settings is on: the tables are copied a little each frame, the guide is written on a
/// worker, and a tab's lines and names go to the page when it asks.
/// While every setting is off nothing runs and nothing is put in the page.
/// </summary>
internal sealed class ChecklistSession
{
    private const double SetupRetrySeconds = 0.5;
    private const double SliceMilliseconds = 2;
    private const int MaxReportedFailures = 10;

    private readonly WebPage _page;
    private readonly PageMailbox _messages;
    private readonly Action<string> _log;
    private readonly GuideState _guide = new();
    private readonly CheckGate _check = new();
    private readonly Stopwatch _slice = new();
    private readonly Func<bool> _isSliceSpent;
    private readonly HashSet<string> _reportedFailures = new();

    private Settings _settings;
    private bool _hasPageBeenTold;
    private bool _isSetupDue;
    private double _nextSetupAt;
    private string _language = "";
    private bool _isChinese;

    private IntPtr _tablesBuilt;
    private string _languageBuilt = "";
    private IntPtr _mapBuilt;
    private bool _isWinterBuilt;
    private SlicedJob? _copy;
    private GameTables? _copying;
    private Task<string[]>? _writing;
    private int _writingStamp;

    public ChecklistSession(WebPage page, PageMailbox messages, Action<string> log)
    {
        _page = page;
        _messages = messages;
        _log = log;
        _isSliceSpent = () => _slice.Elapsed.TotalMilliseconds >= SliceMilliseconds;
    }

    /// <summary>The settings changed. A page that was never told anything is not told that everything is off.</summary>
    public void Use(Settings settings)
    {
        _settings = settings;
        _isSetupDue = settings.IsAnyOn || _hasPageBeenTold;
        _check.Wake();
    }

    /// <summary>The game loaded its tables or a save, or switched language. Safe from any thread.</summary>
    public void GameChanged() => _check.Wake();

    public void Update()
    {
        while (_messages.TryTake(out var message)) Handle(PageCommand.Parse(message));

        if (!_settings.IsAnyOn && !_isSetupDue) return;

        var now = Clock.Now;

        if (_settings.IsAnyOn)
        {
            _page.KeepInstalled(now);

            if (_check.IsDue(now) && Check()) _check.Answered();

            AdvanceBuild();
        }

        if (_isSetupDue && now >= _nextSetupAt)
        {
            _nextSetupAt = now + SetupRetrySeconds;

            if (_page.Call(PageCalls.Setup(_settings, _isChinese, _guide.Stamp)))
            {
                _isSetupDue = false;
                _hasPageBeenTold = true;
            }
        }
    }

    private void Handle(PageCommand command)
    {
        switch (command)
        {
            case PageCommand.Opened:
                _check.Wake();

                break;
            case PageCommand.Need need:
                if (!_settings.NeedsGuide) break;

                if (need.Stamp != _guide.Stamp)
                {
                    _isSetupDue = true;

                    break;
                }

                Send(_guide.Ask(need.Tab, need.Stamp));

                break;
            case PageCommand.NoScript:
                if (_settings.IsAnyOn && _page.Install()) _isSetupDue = true;

                break;
            case PageCommand.Unknown unknown:
                Report("unknown message from the page: " + unknown.Text);

                break;
        }
    }

    private void Send(string? call)
    {
        if (call != null) _page.Call(call);
    }

    /// <summary>
    /// Runs when the game loads its tables or a save or switches language, when a setting changes and when the Codex opens
    /// (the Toolkit's Language setting may have changed by then). A language switch resends the words, and tables the game
    /// loaded afresh, a new language, a new text map or a switch between Autumn and Winter saves start the guide again.
    /// False when the game is not ready or a guide is still being built, so the answer has to wait.
    /// </summary>
    private bool Check()
    {
        var gameLanguage = GameLanguage.Key();
        var isChinese = GameLanguage.IsChinese();
        var language = Words.LanguageKey(gameLanguage, isChinese);

        if (language != _language)
        {
            _language = language;
            _isChinese = isChinese;
            _isSetupDue = true;
        }

        if (gameLanguage.Length == 0) return false;
        if (!_settings.NeedsGuide) return true;
        if (_copy != null || _writing != null) return false;

        var config = GameSingleton.Existing<ConfigManager>();

        if (config == null || !TableCopy.IsLoaded(config)) return false;

        var tables = config._Config_Item_Dict.Pointer;
        var (shown, map) = TableCopy.ShownText(config, _isChinese);
        var isWinter = GameKey.IsCurrentWinterSave;

        if (map == IntPtr.Zero) return false;
        if (tables == _tablesBuilt && language == _languageBuilt && map == _mapBuilt && isWinter == _isWinterBuilt) return true;

        _tablesBuilt = tables;
        _languageBuilt = language;
        _mapBuilt = map;
        _isWinterBuilt = isWinter;
        _copying = new GameTables();
        _copy = new SlicedJob(TableCopy.Steps(config, _copying, shown));
        _writingStamp = _guide.Begin();
        _isSetupDue = true;

        return true;
    }

    private void AdvanceBuild()
    {
        if (_copy != null) AdvanceCopy();

        if (_writing is { IsCompleted: true } writing)
        {
            _writing = null;

            if (writing.IsFaulted) Report("could not write the guide: " + writing.Exception?.GetBaseException().Message);
            else if (_guide.Finish(_writingStamp, writing.Result)) _log("the guide is ready");
        }

        if (_guide.IsReady) Send(_guide.TakeWaiting());
    }

    private void AdvanceCopy()
    {
        try
        {
            _slice.Restart();

            if (!_copy!.Advance(_isSliceSpent)) return;
        }
        catch (Exception ex)
        {
            // Each table is copied before it is read, so this should not happen any more. It stays in case a table still changes.
            // Forget what was built and check again, which starts over.
            _copy = null;
            _copying = null;
            _tablesBuilt = IntPtr.Zero;
            _check.Wake();
            Report("could not read the game's tables, trying again: " + ex.Message);

            return;
        }

        var tables = _copying!;
        var isChinese = _isChinese;
        var isWinter = _isWinterBuilt;
        var stamp = _writingStamp;

        _copy = null;
        _copying = null;
        _writing = Task.Run(() => Write(tables, isChinese, isWinter, stamp));
    }

    /// <summary>Pure .NET work on the copied rows, so it runs off the game's thread.</summary>
    private static string[] Write(GameTables tables, bool isChinese, bool isWinter, int stamp)
    {
        var guide = GuideBuilder.Build(tables, isChinese, isWinter);
        var calls = new string[Guide.TabCount];

        for (var tab = 0; tab < calls.Length; tab++) calls[tab] = PageCalls.Lines(tab, stamp, guide.Tab(tab), guide.Names(tab));

        return calls;
    }

    private void Report(string message)
    {
        if (_reportedFailures.Count < MaxReportedFailures && _reportedFailures.Add(message)) _log(message);
    }
}
