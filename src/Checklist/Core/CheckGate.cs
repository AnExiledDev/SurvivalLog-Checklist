using System.Threading;

namespace Checklist.Core;

/// <summary>
/// When to look at the game's language, tables and save again: once after each wake, then once a second only while the
/// game is not ready to answer. After an answer nothing runs until the next wake.
/// </summary>
public sealed class CheckGate
{
    public const double RetrySeconds = 1;

    private int _wakes = 1;
    private int _answered;
    private int _tried;
    private double _nextTryAt;

    /// <summary>Something the check reads may have changed. Safe from any thread.</summary>
    public void Wake() => Interlocked.Increment(ref _wakes);

    /// <summary>True when the check should run now; tell <see cref="Answered"/> when it got what it needed.</summary>
    public bool IsDue(double now)
    {
        var wakes = Volatile.Read(ref _wakes);

        if (wakes == _answered || (wakes == _tried && now < _nextTryAt)) return false;

        _tried = wakes;
        _nextTryAt = now + RetrySeconds;

        return true;
    }

    /// <summary>The check that just ran is done. A wake that came while it ran still gets a check of its own.</summary>
    public void Answered() => _answered = _tried;
}
