# Smogorguard Installer

The installer is the preferred distribution path for normal users.

Current status:

- Portable self-contained publishing is available through `build/publish-portable.ps1`.
- The initial Inno Setup script is available at `installer/smogorguard.iss`.
- WireGuard is not bundled yet.
- The installer must eventually detect WireGuard for Windows and ask before installing or launching any dependency installer.

The release goal is that a clean Windows 11 x64 system can install and launch Smogorguard without manually installing the .NET runtime.
