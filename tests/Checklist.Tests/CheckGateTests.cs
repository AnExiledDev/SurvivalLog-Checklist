using Checklist.Core;
using Xunit;

namespace Checklist.Tests;

/// <summary>The game is looked at after something changed and while it is not ready to answer, and never otherwise.</summary>
public class CheckGateTests
{
    [Fact]
    public void Once_answered_nothing_runs_until_the_next_wake()
    {
        var gate = new CheckGate();

        Assert.True(gate.IsDue(0));

        gate.Answered();

        Assert.False(gate.IsDue(1));
        Assert.False(gate.IsDue(100000));

        gate.Wake();

        Assert.True(gate.IsDue(100000));
    }

    [Fact]
    public void A_game_that_is_not_ready_is_asked_again_once_a_second()
    {
        var gate = new CheckGate();

        Assert.True(gate.IsDue(10));
        Assert.False(gate.IsDue(10.5));
        Assert.True(gate.IsDue(11));
        Assert.False(gate.IsDue(11.9));
    }

    [Fact]
    public void A_wake_does_not_wait_for_the_retry()
    {
        var gate = new CheckGate();

        gate.IsDue(10);
        gate.Wake();

        Assert.True(gate.IsDue(10.1));
    }

    [Fact]
    public void A_wake_during_a_check_gets_its_own_check()
    {
        var gate = new CheckGate();

        gate.IsDue(0);
        gate.Wake();
        gate.Answered();

        Assert.True(gate.IsDue(0.1));

        gate.Answered();

        Assert.False(gate.IsDue(50));
    }
}
