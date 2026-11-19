using System;
using System.IO;
using System.Threading.Tasks;
using AstriaXFloat.App.ViewModels;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;
using AstriaXFloat.Core.Services;
using Xunit;

namespace AstriaXFloat.Tests.Unit;

public class ExpandedDashboardTests
{
    private sealed class FakeAudioService : IAudioMonitorService
    {
        public float CurrentVolume => 0.5f;
        public bool IsMuted { get; private set; }

#pragma warning disable CS0067
        public event EventHandler<AudioVolumeChangedEventArgs>? VolumeChanged;
#pragma warning restore CS0067

        public void Start() { }
        public void Stop() { }
        public void SetVolume(float level) { }
        public void ToggleMute() => IsMuted = !IsMuted;
        public void Dispose() { }
    }

    private sealed class FakeKeepAwakeService : IKeepAwakeService
    {
        public bool IsKeepAwakeActive { get; private set; }
        public void SetKeepAwake(bool enable) => IsKeepAwakeActive = enable;
        public void Toggle() => IsKeepAwakeActive = !IsKeepAwakeActive;
        public void Dispose() => IsKeepAwakeActive = false;
    }

    private sealed class FakeMediaMonitorService : IMediaMonitorService
    {
        public MediaTrackInfo CurrentTrack { get; set; } = new();
        public bool IsAvailable => true;

#pragma warning disable CS0067
        public event EventHandler<MediaTrackInfo>? TrackChanged;
        public event EventHandler<bool>? PlaybackStateChanged;
#pragma warning restore CS0067

        public Task StartAsync() => Task.CompletedTask;
        public Task StopAsync() => Task.CompletedTask;
        public Task<bool> PlayPauseAsync() => Task.FromResult(true);
        public Task<bool> NextAsync() => Task.FromResult(true);
        public Task<bool> PreviousAsync() => Task.FromResult(true);
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private static (ExpandedDashboardViewModel vm, FakeKeepAwakeService keepAwake) CreateViewModel()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "Astria_ExpDash_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        var configService = new ResilientConfigService(tempDir);
        var stateMachine = new IslandStateMachine();
        var mediaService = new FakeMediaMonitorService();
        var mediaVm = new MediaViewModel(mediaService);
        var audio = new FakeAudioService();
        var keepAwake = new FakeKeepAwakeService();

        var vm = new ExpandedDashboardViewModel(
            configService,
            stateMachine,
            mediaVm,
            audio,
            keepAwake,
            () => { });

        return (vm, keepAwake);
    }

    [Fact]
    public void Pagination_DefaultsToPage1_SwitchesAcrossAllThreePages()
    {
        var (vm, _) = CreateViewModel();

        Assert.Equal(0, vm.CurrentPage);
        Assert.True(vm.IsPage1);
        Assert.False(vm.IsPage2);
        Assert.False(vm.IsPage3);

        vm.NextPageCommand.Execute(null);
        Assert.Equal(1, vm.CurrentPage);
        Assert.False(vm.IsPage1);
        Assert.True(vm.IsPage2);
        Assert.False(vm.IsPage3);

        vm.NextPageCommand.Execute(null);
        Assert.Equal(2, vm.CurrentPage);
        Assert.False(vm.IsPage1);
        Assert.False(vm.IsPage2);
        Assert.True(vm.IsPage3);

        vm.NextPageCommand.Execute(null);
        Assert.Equal(0, vm.CurrentPage);
        Assert.True(vm.IsPage1);

        vm.PreviousPageCommand.Execute(null);
        Assert.Equal(2, vm.CurrentPage);
        Assert.True(vm.IsPage3);
    }

    [Fact]
    public void HoverOption_UpdatesHoverStateAndBannerText()
    {
        var (vm, _) = CreateViewModel();

        Assert.False(vm.IsOptionHovered);

        vm.SetHover("Focus Timer", "25:00 countdown timer");
        Assert.True(vm.IsOptionHovered);
        Assert.Equal("Focus Timer", vm.HoveredOptionName);
        Assert.Equal("25:00 countdown timer", vm.HoveredOptionDescription);
        Assert.Contains("Focus Timer · 25:00 countdown timer", vm.ActiveBannerText);

        vm.ClearHover();
        Assert.False(vm.IsOptionHovered);
        Assert.True(string.IsNullOrEmpty(vm.HoveredOptionName));
    }

    [Fact]
    public void Counter_IncrementsAndDecrementsCorrectly()
    {
        var (vm, _) = CreateViewModel();

        Assert.Equal(3, vm.CounterValue);

        vm.IncrementCounterCommand.Execute(null);
        Assert.Equal(4, vm.CounterValue);

        vm.DecrementCounterCommand.Execute(null);
        Assert.Equal(3, vm.CounterValue);

        vm.DecrementCounterCommand.Execute(null);
        Assert.Equal(2, vm.CounterValue);
    }

    [Fact]
    public void PomodoroTimer_Toggle_ControlsRunningState()
    {
        var (vm, _) = CreateViewModel();

        Assert.False(vm.IsTimerRunning);
        Assert.Equal("25:00", vm.TimerDisplay);

        vm.ToggleTimerCommand.Execute(null);
        Assert.True(vm.IsTimerRunning);

        vm.ToggleTimerCommand.Execute(null);
        Assert.False(vm.IsTimerRunning);
    }

    [Fact]
    public void PomodoroTimer_AddAndSubtractMinute_AdjustsDisplay()
    {
        var (vm, _) = CreateViewModel();

        vm.AddTimerMinuteCommand.Execute(null);
        Assert.Equal("30:00", vm.TimerDisplay);

        vm.SubtractTimerMinuteCommand.Execute(null);
        Assert.Equal("25:00", vm.TimerDisplay);
    }

    [Fact]
    public void KeepAwake_Toggle_UpdatesViewModelState()
    {
        var (vm, keepAwake) = CreateViewModel();

        Assert.False(vm.IsCoffeeActive);

        vm.ToggleCoffeeCommand.Execute(null);
        Assert.True(vm.IsCoffeeActive);
        Assert.True(keepAwake.IsKeepAwakeActive);

        vm.ToggleCoffeeCommand.Execute(null);
        Assert.False(vm.IsCoffeeActive);
        Assert.False(keepAwake.IsKeepAwakeActive);
    }

    [Fact]
    public void Todo_Toggle_DecrementsOrResetsTaskCount()
    {
        var (vm, _) = CreateViewModel();

        Assert.Equal(2, vm.TodoCount);

        vm.ToggleTodoCommand.Execute(null);
        Assert.Equal(1, vm.TodoCount);

        vm.ToggleTodoCommand.Execute(null);
        Assert.Equal(0, vm.TodoCount);
        Assert.Equal("All completed!", vm.TodoTitle);

        vm.ToggleTodoCommand.Execute(null);
        Assert.Equal(3, vm.TodoCount);
    }

    [Fact]
    public void RefreshOnExpand_UpdatesDateStringsAndLoadsPlugins()
    {
        var (vm, _) = CreateViewModel();

        vm.RefreshOnExpand();

        Assert.False(string.IsNullOrWhiteSpace(vm.DayOfWeekShort));
        Assert.False(string.IsNullOrWhiteSpace(vm.DayOfMonth));
        Assert.NotNull(vm.ClipboardPreview);
        Assert.NotEmpty(vm.EnabledPlugins);
    }
}
