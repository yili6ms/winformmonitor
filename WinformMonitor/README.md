# Winform Monitor

Small floating Windows Forms monitor that shows CPU, memory, disk, and network usage with a frosted/blurred UI. It can stay on top, minimizes to the taskbar, and paints a taskbar badge showing CPU load.

## Features
- Live CPU, RAM, system drive, and total network throughput.
- Always-on-top toggle and minimize support.
- Acrylic-style gradient background with DWM blur when available.
- Taskbar overlay badge that displays the current CPU percentage.

## Requirements
- Windows 10 or later with .NET 8/10 SDK and Desktop Runtime.
- Desktop Composition (DWM) for blur; falls back gracefully if unavailable.

## Build & Run
```powershell
cd WinformMonitor
dotnet run
```
The built executable lives in `WinformMonitor/bin/Debug/net10.0-windows/` after a build.

## Notes
- Network stats sum all active adapters except loopback/tunnel types.
- Taskbar overlay may be skipped on systems where the taskbar COM API is unavailable.
- Blur uses `DwmEnableBlurBehindWindow`; if composition is disabled, the app still runs with a gradient background.

## License
MIT (feel free to adapt and extend).
