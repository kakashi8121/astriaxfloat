using System.Runtime.InteropServices;
using AstriaXFloat.Core.Interfaces;
using AstriaXFloat.Platform.Native.CoreAudio;

namespace AstriaXFloat.Platform.Services;

public sealed class CoreAudioVolumeMonitor : IAudioMonitorService, IAudioEndpointVolumeCallback
{
    private readonly ILogService? _logger;
    private IMMDeviceEnumerator? _deviceEnumerator;
    private IMMDevice? _defaultDevice;
    private IAudioEndpointVolume? _endpointVolume;
    private bool _isRegistered;
    private readonly object _lock = new();

    public float CurrentVolume { get; private set; } = 0.5f;
    public bool IsMuted { get; private set; }

    public event EventHandler<AudioVolumeChangedEventArgs>? VolumeChanged;

    public CoreAudioVolumeMonitor(ILogService? logger = null)
    {
        _logger = logger;
    }

    public void Start()
    {
        lock (_lock)
        {
            if (_isRegistered)
            {
                return;
            }

            try
            {
                _deviceEnumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
                int hr = _deviceEnumerator.GetDefaultAudioEndpoint(EDataFlow.eRender, ERole.eMultimedia, out _defaultDevice);
                if (hr != 0 || _defaultDevice == null)
                {
                    _logger?.Warning($"Failed to get default audio endpoint (HR: 0x{hr:X})");
                    return;
                }

                Guid iidIAudioEndpointVolume = typeof(IAudioEndpointVolume).GUID;
                hr = _defaultDevice.Activate(ref iidIAudioEndpointVolume, 1 /* CLSCTX_INPROC_SERVER */, nint.Zero, out object epObj);
                if (hr != 0 || epObj == null)
                {
                    _logger?.Warning($"Failed to activate IAudioEndpointVolume (HR: 0x{hr:X})");
                    return;
                }

                _endpointVolume = (IAudioEndpointVolume)epObj;

                _endpointVolume.GetMasterVolumeLevelScalar(out float level);
                CurrentVolume = level;

                _endpointVolume.GetMute(out bool mute);
                IsMuted = mute;

                hr = _endpointVolume.RegisterControlChangeNotify(this);
                if (hr == 0)
                {
                    _isRegistered = true;
                    _logger?.Info("CoreAudio volume notification callback registered successfully.");
                }
            }
            catch (Exception ex)
            {
                _logger?.Error("CoreAudio volume monitor initialization error.", ex);
            }
        }
    }

    public void Stop()
    {
        lock (_lock)
        {
            if (!_isRegistered || _endpointVolume == null)
            {
                return;
            }

            try
            {
                _endpointVolume.UnregisterControlChangeNotify(this);
                _isRegistered = false;
            }
            catch (Exception ex)
            {
                _logger?.Warning("Error unregistering CoreAudio notification callback.", ex);
            }
            finally
            {
                if (_endpointVolume != null)
                {
                    Marshal.ReleaseComObject(_endpointVolume);
                    _endpointVolume = null;
                }
                if (_defaultDevice != null)
                {
                    Marshal.ReleaseComObject(_defaultDevice);
                    _defaultDevice = null;
                }
                if (_deviceEnumerator != null)
                {
                    Marshal.ReleaseComObject(_deviceEnumerator);
                    _deviceEnumerator = null;
                }
            }
        }
    }

    public int OnNotify(nint pNotify)
    {
        try
        {
            if (pNotify == nint.Zero)
            {
                return 0;
            }

            var notifyData = Marshal.PtrToStructure<AUDIO_VOLUME_NOTIFICATION_DATA>(pNotify);
            CurrentVolume = notifyData.fMasterVolume;
            IsMuted = notifyData.bMuted;

            VolumeChanged?.Invoke(this, new AudioVolumeChangedEventArgs(CurrentVolume, IsMuted));
        }
        catch (Exception ex)
        {
            _logger?.Warning("Exception inside CoreAudio volume OnNotify callback.", ex);
        }

        return 0;
    }

    public void SetVolume(float level)
    {
        lock (_lock)
        {
            if (_endpointVolume == null) return;
            try
            {
                float clamped = Math.Clamp(level, 0.0f, 1.0f);
                Guid context = Guid.Empty;
                _endpointVolume.SetMasterVolumeLevelScalar(clamped, ref context);
            }
            catch (Exception ex)
            {
                _logger?.Error("Failed to set volume scalar.", ex);
            }
        }
    }

    public void ToggleMute()
    {
        lock (_lock)
        {
            if (_endpointVolume == null) return;
            try
            {
                Guid context = Guid.Empty;
                _endpointVolume.SetMute(!IsMuted, ref context);
            }
            catch (Exception ex)
            {
                _logger?.Error("Failed to toggle mute.", ex);
            }
        }
    }

    public void Dispose()
    {
        Stop();
    }
}
