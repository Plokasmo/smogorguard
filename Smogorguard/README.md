# Smogorguard

Smogorguard is a Windows-only open-source WPF application shell for future WireGuard-adjacent workflows. Phase 1 is intentionally a safe skeleton: it contains navigation, placeholder screens, settings/result models, Serilog file logging, and a read-only log viewer.

No WireGuard control, firewall changes, routing changes, kill switch behavior, UPnP, or administrator-level operations are implemented in this phase.

## Requirements

- Windows
- .NET 8 SDK or newer with Windows Desktop/WPF support

## Run

```powershell
dotnet restore
dotnet build
dotnet run --project src/Smogorguard.App
```

## Test

```powershell
dotnet test
```

## Portable Windows Build

Use the portable publish script to create a self-contained Windows x64 build. This output is intended to launch on clean Windows 11 systems without requiring a separate .NET runtime installation.

```powershell
.\build\publish-portable.ps1
```

If local script execution is disabled on the machine, run:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build\publish-portable.ps1
```

The script writes output to `artifacts\portable\Smogorguard-win-x64` and creates `artifacts\Smogorguard-portable-win-x64.zip`.

## Installer Build

The early Inno Setup script packages the self-contained portable output as a per-user installer. It does not install WireGuard yet; it only warns when WireGuard is missing.

```powershell
.\build\publish-installer.ps1
```

If local script execution is disabled:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build\publish-installer.ps1
```

## Preview Checklist

- Open `artifacts\portable\Smogorguard-win-x64\Smogorguard.App.exe`.
- Confirm Dashboard shows dependency status without requiring administrator rights.
- Open Setup Wizard and create a draft Client session.
- Open Sessions and click Reload to see the draft session.
- Import `samples\sample-client-split-tunnel.conf`.
- Open Logs, click Refresh, then Export.
- Open Settings, enable Advanced Mode, keep confirmation prompts enabled, and save.

## Project Layout

- `src/Smogorguard.App` - WPF application, views, view models, theme, logging bootstrap
- `src/Smogorguard.Core` - shared models such as app settings and operation results
- `src/Smogorguard.Tests` - basic unit tests for shared core behavior
- `docs`, `installer`, `build`, `samples` - reserved for future project assets

The app log is written to `%LOCALAPPDATA%\Smogorguard\logs\smogorguard.log` and can be viewed from the Logs screen.
