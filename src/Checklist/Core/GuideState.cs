namespace Checklist.Core;

/// <summary>
/// Which guide the page should hold and which tabs it is waiting for. Every new build of the guide (the tables were
/// loaded afresh, or the language changed) gets a new stamp; a request that names an older stamp is dropped, since
/// the page is about to be told the new one and will ask again.
/// </summary>
public sealed class GuideState
{
    private readonly bool[] _wanted = new bool[Guide.TabCount];
    private string[]? _calls;

    /// <summary>0 until the first build starts.</summary>
    public int Stamp { get; private set; }

    public bool IsReady => _calls != null;

    /// <summary>A new build starts: what was built before and what was asked for no longer count.</summary>
    public int Begin()
    {
        _calls = null;

        for (var tab = 0; tab < _wanted.Length; tab++) _wanted[tab] = false;

        return ++Stamp;
    }

    /// <summary>The build with this stamp is done. False when a newer build has started since.</summary>
    public bool Finish(int stamp, string[] calls)
    {
        if (stamp != Stamp || calls.Length != Guide.TabCount) return false;

        _calls = calls;

        return true;
    }

    /// <summary>The page asks for a tab. Gives the call to send now, or null while the guide is being built or the request is stale.</summary>
    public string? Ask(int tab, int stamp)
    {
        if (stamp != Stamp || tab < 0 || tab >= _wanted.Length) return null;

        if (_calls != null) return _calls[tab];

        _wanted[tab] = true;

        return null;
    }

    /// <summary>The next tab asked for while the guide was being built, once it is ready; null when none is left.</summary>
    public string? TakeWaiting()
    {
        if (_calls == null) return null;

        for (var tab = 0; tab < _wanted.Length; tab++)
        {
            if (!_wanted[tab]) continue;

            _wanted[tab] = false;

            return _calls[tab];
        }

        return null;
    }
}
