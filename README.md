# AstriaXFloat — Desktop Dynamic Island

**Developer:** `sriharee(Kakashi)`  
**Platform:** Windows 10 & 11 (64-bit)  
**Framework:** .NET 9.0 WPF (`net9.0-windows10.0.19041.0`)  
**Design:** Glass V2 (Native DWM Acrylic, Mica, and translucent fallback)  

---

## Overview

**AstriaXFloat** is an event-driven desktop customization utility providing a dynamic island floating interface anchored at the top-center of the screen.

### Key Capabilities
- **Event-Driven Architecture:** Operates with 0% idle CPU overhead by subscribing strictly to OS kernel events, CoreAudio hardware volume notifications, and WinRT System Media Transport Controls (SMTC) without polling loops.
- **Glass V2 Aesthetics:** Fluent translucent design supporting Windows 11 Mica, Transient Acrylic, and frosted glass shader fallback with non-activating layered windows (`WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW`).
- **Dynamic Island States:**
  1. **Idle:** Compact pill (160x32px) displaying time, battery glyph, and status indicators.
  2. **HoverPeek:** Expands smoothly (220x36px) showing date, full time, and battery percentage.
  3. **Expanded:** Comprehensive glass card (460x180px) with digital clock, weather summary, media player with track scrubber, and system gauges.
  4. **Media:** Automatically peeks when media playback occurs, providing track details, soundwave visualizer, and playback controls.
  5. **System HUD:** Transient feedback (240x44px) for volume, brightness, battery, and microphone status changes.
  6. **Notifications:** Toast banner preview (380x64px) with app title, snippet, and privacy masking mode.
- **Profiles:** Pre-tuned profiles for Minimal, Gaming (auto-hides on fullscreen applications), Work, Battery Saver, and Custom.
- **Resilient Configuration:** Transactional atomic saves, automated backups, and corruption recovery.
- **Customization Center:** Settings window for adjusting geometry, appearance, filters, sensors, and hotkeys.

---

## Build and Run

```powershell
# Run unit test suite
dotnet test

# Build and package portable standalone release
powershell -ExecutionPolicy Bypass -File build/build-all.ps1
```

### Artifacts
- **Standalone Executable:** `dist/portable/AstriaXFloat.exe`
- **Portable Distribution:** `dist/AstriaXFloat-v1.0-Portable-x64.zip`
- **Installer Script:** `build/installer.iss` (Inno Setup)
