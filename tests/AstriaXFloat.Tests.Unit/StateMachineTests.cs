using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Core.Services;

namespace AstriaXFloat.Tests.Unit;

public sealed class StateMachineTests
{
    [Fact]
    public void InitialState_IsIdle()
    {
        // Arrange & Act
        using var stateMachine = new IslandStateMachine();

        // Assert
        Assert.Equal(IslandState.Idle, stateMachine.CurrentState);
        Assert.False(stateMachine.IsPaused);
    }

    [Fact]
    public void RequestState_HigherPriorityPreemptsLowerPriority()
    {
        // Arrange
        using var stateMachine = new IslandStateMachine();

        // Act 1: HoverPeek (Priority 20)
        bool hoverAccepted = stateMachine.RequestState(IslandState.HoverPeek, StatePriority.HoverPeek);
        Assert.True(hoverAccepted);
        Assert.Equal(IslandState.HoverPeek, stateMachine.CurrentState);

        // Act 2: System HUD (Priority 50) arrives
        var hudEvent = new SystemHudEvent
        {
            Type = HudEventType.Volume,
            Title = "Volume",
            Value = 75.0
        };
        bool hudAccepted = stateMachine.RequestState(IslandState.SystemHud, StatePriority.SystemHud, hudEvent);

        // Assert
        Assert.True(hudAccepted);
        Assert.Equal(IslandState.SystemHud, stateMachine.CurrentState);
        Assert.Equal(hudEvent, stateMachine.CurrentContext);

        // Act 3: Lower priority request while System HUD is active should be rejected
        bool mediaAccepted = stateMachine.RequestState(IslandState.Media, StatePriority.Media);
        Assert.False(mediaAccepted);
        Assert.Equal(IslandState.SystemHud, stateMachine.CurrentState);
    }

    [Fact]
    public void CollapseToIdle_RestoresIdleState()
    {
        // Arrange
        using var stateMachine = new IslandStateMachine();
        stateMachine.RequestState(IslandState.Expanded, StatePriority.Expanded);
        Assert.Equal(IslandState.Expanded, stateMachine.CurrentState);

        // Act
        stateMachine.CollapseToIdle();

        // Assert
        Assert.Equal(IslandState.Idle, stateMachine.CurrentState);
    }

    [Fact]
    public void SetPaused_TransitionsToHiddenAndBlocksRequests()
    {
        // Arrange
        using var stateMachine = new IslandStateMachine();

        // Act
        stateMachine.SetPaused(true);

        // Assert
        Assert.True(stateMachine.IsPaused);
        Assert.Equal(IslandState.Hidden, stateMachine.CurrentState);

        // Attempt normal state request
        bool accepted = stateMachine.RequestState(IslandState.Expanded, StatePriority.Expanded);
        Assert.False(accepted);
        Assert.Equal(IslandState.Hidden, stateMachine.CurrentState);

        // Resume
        stateMachine.SetPaused(false);
        Assert.False(stateMachine.IsPaused);
        Assert.Equal(IslandState.Idle, stateMachine.CurrentState);
    }

    [Fact]
    public async Task RequestState_WithAutoCollapseDuration_CollapsesBackToIdle()
    {
        // Arrange
        using var stateMachine = new IslandStateMachine();

        // Act: 100ms duration
        stateMachine.RequestState(IslandState.SystemHud, StatePriority.SystemHud, null, TimeSpan.FromMilliseconds(100));
        Assert.Equal(IslandState.SystemHud, stateMachine.CurrentState);

        // Wait for auto collapse
        await Task.Delay(250);

        // Assert
        Assert.Equal(IslandState.Idle, stateMachine.CurrentState);
    }
}
