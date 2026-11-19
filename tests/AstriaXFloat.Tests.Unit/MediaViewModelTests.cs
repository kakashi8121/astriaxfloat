using AstriaXFloat.App.ViewModels;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Core.Models;

namespace AstriaXFloat.Tests.Unit;

public sealed class MediaViewModelTests
{
    private sealed class MockMediaMonitorService : IMediaMonitorService
    {
        public MediaTrackInfo CurrentTrack { get; set; } = new();
        public bool IsAvailable => true;

#pragma warning disable CS0067
        public event EventHandler<MediaTrackInfo>? TrackChanged;
        public event EventHandler<bool>? PlaybackStateChanged;
#pragma warning restore CS0067

        public bool PlayPauseCalled { get; private set; }
        public bool NextCalled { get; private set; }
        public bool PreviousCalled { get; private set; }

        public Task StartAsync() => Task.CompletedTask;
        public Task StopAsync() => Task.CompletedTask;

        public Task<bool> PlayPauseAsync()
        {
            PlayPauseCalled = true;
            return Task.FromResult(true);
        }

        public Task<bool> NextAsync()
        {
            NextCalled = true;
            return Task.FromResult(true);
        }

        public Task<bool> PreviousAsync()
        {
            PreviousCalled = true;
            return Task.FromResult(true);
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    [Fact]
    public void MediaViewModel_InitializesWithTrackInfo()
    {
        // Arrange
        var mockService = new MockMediaMonitorService
        {
            CurrentTrack = new MediaTrackInfo
            {
                Title = "Ambient Echoes",
                Artist = "Synth Horizon",
                IsPlaying = true,
                Duration = TimeSpan.FromSeconds(240),
                Position = TimeSpan.FromSeconds(120)
            }
        };

        // Act
        var vm = new MediaViewModel(mockService);

        // Assert
        Assert.Equal("Ambient Echoes", vm.Title);
        Assert.Equal("Synth Horizon", vm.Artist);
        Assert.True(vm.IsPlaying);
        Assert.Equal(50.0, vm.ProgressPercentage);
    }

    [Fact]
    public void MediaViewModel_CommandsTriggerServiceMethods()
    {
        // Arrange
        var mockService = new MockMediaMonitorService();
        var vm = new MediaViewModel(mockService);

        // Act
        vm.PlayPauseCommand.Execute(null);
        vm.NextCommand.Execute(null);
        vm.PreviousCommand.Execute(null);

        // Assert
        Assert.True(mockService.PlayPauseCalled);
        Assert.True(mockService.NextCalled);
        Assert.True(mockService.PreviousCalled);
    }
}
