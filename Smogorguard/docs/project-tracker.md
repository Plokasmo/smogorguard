# Smogorguard Project Tracker

This file tracks what is done and what must be completed. The top priority is that Smogorguard can be installed and launched on a clean Windows 11 x64 system even when .NET, WireGuard, and other expected packages are not already installed.

## P0 Priority: Runs On Clean Windows 11

- [x] Create a self-contained Windows x64 publish profile so the app does not require the user to install the .NET runtime manually.
- [x] Create an initial Inno Setup installer script as the main distribution method.
- [ ] Make the installer detect whether WireGuard for Windows is installed.
- [ ] Make the installer offer to install WireGuard when missing, with a clear user confirmation first.
- [ ] Document whether WireGuard is bundled, downloaded, or manually obtained, including license and source details.
- [ ] Make installer elevation explicit: only ask for administrator rights when required, and explain why.
- [x] Add startup dependency checks inside the app for WireGuard, writable log path, writable config path, and required permissions.
- [x] Show friendly in-app messages when dependencies are missing instead of crashing or failing silently.
- [x] Create a portable ZIP build.
- [ ] Decide whether the portable ZIP is self-contained; if it is not, show a clear runtime-missing message.
- [ ] Test installer on a clean Windows 11 x64 VM with no .NET SDK, no .NET Desktop Runtime, and no WireGuard installed.
- [ ] Test portable ZIP on a clean Windows 11 x64 VM with no .NET SDK and no .NET Desktop Runtime installed.
- [ ] Add release checklist for Windows 10/11 x64 compatibility.

## Done

- [x] Created solution file: `Smogorguard.sln`.
- [x] Created WPF app project: `src/Smogorguard.App`.
- [x] Created core library project: `src/Smogorguard.Core`.
- [x] Created test project: `src/Smogorguard.Tests`.
- [x] Added dark WPF theme.
- [x] Added main window with sidebar navigation.
- [x] Added navigation entries for Dashboard, Setup Wizard, Sessions, Server, Client, Pro Mode, Logs, and Settings.
- [x] Added MVVM-style folders for views, view models, services, infrastructure, and theme resources.
- [x] Added basic view models for all current screens.
- [x] Added placeholder views for all current screens.
- [x] Added `AppSettings` model.
- [x] Added `OperationResult` and `OperationResult<T>` models.
- [x] Added Serilog file logging.
- [x] Added basic Logs screen that reads the current app log file.
- [x] Added initial README with build, run, and test instructions.
- [x] Added basic unit tests for `OperationResult`.
- [x] Added initial session/config models.
- [x] Added JSON session storage.
- [x] Added DPAPI-backed secure storage service for private keys.
- [x] Added WireGuard config generation and client config import parser.
- [x] Added Sessions screen create, edit, duplicate, delete, import, export, save, and reload workflow.
- [x] Added startup dependency summary on the Dashboard.
- [x] Added self-contained Windows x64 portable publish script.
- [x] Added initial per-user Inno Setup installer script.
- [x] Changed installer publishing to use its own staging payload folder so it does not conflict with a running portable preview build.
- [x] Fixed Logs screen read-only binding crash found during preview testing.
- [x] Added log export button to the Logs screen.
- [x] Added session validation messages and warnings to the Sessions screen.
- [x] Added beginner Setup Wizard draft-session flow.
- [x] Added explicit permission requirement catalog for safety-sensitive actions.
- [x] Added per-user settings storage with Advanced Mode and confirmation preferences.
- [x] Improved dark-theme selection brushes to avoid white-on-white selected text.
- [x] Moved Save/Reload/Validate wizard actions above scrollable forms so they remain visible in smaller windows.
- [x] Reworked Setup Wizard into actual step-based Easy Mode pages.
- [x] Clarified Pro Mode as the Advanced Mode page for routing and technical options.
- [x] Replaced Setup Wizard role dropdown with clear Client/Server role buttons.
- [x] Hid Create Draft Session until the final Setup Wizard review step.
- [x] Made Pro Mode planning options selectable without applying network changes.
- [x] Softened accent colors and improved body text readability.
- [x] Added stronger validation for server address text, port range, VPN address CIDR, and Allowed IPs CIDR lists.
- [x] Added `Validate settings` actions to help detect bad setup text before saving/exporting.
- [x] Split Sessions into `Settings` and `Connection` sections.
- [x] Removed the Sessions `Type` dropdown and replaced it with readable Client/Server buttons.
- [x] Moved session deletion into the Sessions `Settings` section only.
- [x] Kept config import/export in the Sessions `Connection` section.
- [x] Added dark rounded explanation tooltips for advanced and safety-sensitive options.
- [x] Added Settings debug `Full restart` action with two confirmation prompts.
- [x] Changed Settings debug `Full restart` to relaunch the app after reset.
- [x] Made Setup Wizard `Validate settings` visible only on the basics step when visible text looks invalid.
- [x] Fixed full-tunnel explanation display to avoid long clipped tooltip text.
- [x] Added guided Server tab foundation with endpoint, listen port, VPN address, first client fields, validation, server config preview, client config preview, and save draft.
- [x] Added WireGuard `wg.exe` detection for official key generation.
- [x] Added key generation service that calls official WireGuard tools instead of implementing crypto internally.
- [x] Added server-side buttons to generate server and first-client key pairs through `wg.exe`.
- [x] Added Client tab quick setup with public endpoint, server public key, client key generation, config preview, and save draft.
- [x] Added Dashboard connection/dependency state summary.
- [x] Added Dashboard `Refresh status` action that reads live WireGuard status through `wg.exe show` when available.
- [x] Added config file saving to `%LOCALAPPDATA%\Smogorguard\configs`.
- [x] Added Server tab first real-life test actions: save server/client configs, open/remove UDP firewall rule, install/remove server tunnel service.
- [x] Added Client tab first real-life test actions: save client config and install/remove client tunnel service.
- [x] Added explicit in-app confirmations before firewall or WireGuard tunnel service changes.
- [x] Verified `dotnet build` succeeds.
- [x] Verified `dotnet test` succeeds.

## Not Done Yet

- [x] Confirm target framework strategy for now: stay on .NET 8 while the app is moving quickly, because self-contained Windows x64 publishing already works. Revisit .NET 10 before a public release.
- [x] Add `appsettings.json`.
- [x] Add dependency status model.
- [x] Add log entry model.
- [x] Add session models: `VpnSession`, `VpnSessionType`, `WireGuardConfig`, `PeerConfig`, `ServerSettings`, and `ClientSettings`.
- [x] Add session storage using local JSON files.
- [x] Add DPAPI secure storage for private keys and sensitive values.
- [x] Add WireGuard config parser.
- [x] Add server config generator.
- [x] Add client config generator.
- [x] Add `.conf` import and export.
- [x] Add public IP or domain input and validation.
- [ ] Add stronger port input validation and user-facing validation styling.
- [x] Add max clients input and validation.
- [x] Add WireGuard key generation workflow.
- [ ] Add stronger WireGuard key format validation.
- [ ] Add server-side client peer allocation and duplicate IP prevention.
- [ ] Add session connect and disconnect UI flow.
- [x] Add session create, edit, duplicate, delete, import, and export UI flow.
- [x] Add WireGuard detection.
- [x] Add admin permission detection.
- [x] Add initial WireGuard tunnel service install/remove integration.
- [ ] Add tunnel install, start, stop, and remove actions with explicit confirmation.
- [x] Add initial real server/client status display through `wg.exe show`.
- [ ] Add last handshake and traffic display where available.
- [x] Add installer script in `installer/smogorguard.iss`.
- [x] Add portable publish script in `build/publish-portable.ps1`.
- [x] Add installer publish script in `build/publish-installer.ps1`.
- [x] Add build and clean scripts.
- [x] Add sample server config.
- [x] Add sample full-tunnel client config.
- [x] Add sample split-tunnel client config.
- [x] Add sample sessions JSON.
- [ ] Add system tray support.
- [x] Add initial Easy Mode setup wizard flow.
- [ ] Add Pro Mode advanced settings UI.
- [ ] Add structured log export from Logs screen.
- [ ] Add full documentation under `docs/`.
- [ ] Add screenshots for documentation and release pages.

## Safety-Gated Features

These features must never run silently. They need explicit confirmation, clear warnings, logging, and a reversible path.

- [x] Firewall rule creation and removal.
- [ ] Routing changes.
- [ ] Full-tunnel enable and disable.
- [ ] Kill switch enable and disable.
- [ ] Emergency network restore for kill switch.
- [ ] UPnP port forwarding attempt.
- [x] WireGuard tunnel service creation and removal.
- [x] Elevated/admin operations for the current firewall and tunnel-service MVP actions.

## First Real-Life Test Checklist

- [ ] Install WireGuard for Windows on the server PC.
- [ ] Open Smogorguard and confirm Dashboard detects `wireguard.exe` and `wg.exe`.
- [ ] Server tab: enter the server public IP/domain, keep port `51820`, generate server keys, generate first client keys, and generate config preview.
- [ ] Server tab: save config files and note the server/client config paths shown in the status text.
- [ ] Server tab: click `Open UDP firewall`, approve the Smogorguard confirmation, then approve Windows UAC.
- [ ] Server tab: click `Install server tunnel`, approve the Smogorguard confirmation, then approve Windows UAC.
- [ ] Dashboard: click `Refresh status` and confirm `wg.exe show` reports the tunnel or reports a clear error.
- [ ] Client PC: install WireGuard for Windows, copy/import the generated first client config, and test handshake.
- [ ] After testing: remove the server tunnel and firewall rule from the Server tab.

## Phase Plan

- [x] Phase 1: App skeleton, dark theme, navigation, settings model, operation result model, logging, logs screen, README.
- [ ] Phase 2: Sessions, config generation, import/export, DPAPI key protection. Core foundation is implemented; key generation, stronger validation, and richer server/client flows still need work.
- [ ] Phase 3: WireGuard detection and controlled WireGuard service integration.
- [ ] Phase 4: Installer, self-contained publishing, portable ZIP, dependency handling.
- [ ] Phase 5: Advanced networking, full tunnel, split tunnel, firewall helper, kill switch, diagnostics, optional UPnP.
- [ ] Phase 6: Testing, troubleshooting docs, error codes, screenshots, release packaging.

## Clean Windows 11 Acceptance Test

- [ ] Start from a clean Windows 11 x64 VM.
- [ ] Confirm no .NET SDK is installed.
- [ ] Confirm no .NET Desktop Runtime is installed, unless the selected packaging strategy intentionally requires it.
- [ ] Confirm WireGuard for Windows is not installed.
- [ ] Run the Smogorguard installer.
- [ ] Confirm the installer explains every dependency action before doing it.
- [ ] Confirm the installed app launches without manual package installation.
- [ ] Confirm missing WireGuard is detected and explained.
- [ ] Confirm logs are written to `%LOCALAPPDATA%\Smogorguard\logs`.
- [ ] Confirm the Logs screen opens without crashing.
- [ ] Confirm the app can be uninstalled cleanly.
- [ ] Repeat the launch test as a non-admin user.
- [ ] Repeat the install test on Windows 10 x64 before first public release.

## Notes

- The installer is the priority distribution method.
- The portable ZIP is required, but secondary.
- The app must stay transparent: no hidden firewall, routing, kill-switch, UPnP, service, or admin-level operations.
- Dependency handling should fail soft: show the user what is missing and how Smogorguard can help fix it.
- Current installer build blocker: Inno Setup 6 is not installed on this development PC, so `build/publish-installer.ps1` can stage the self-contained app payload but cannot compile `Smogorguard-Setup-win-x64.exe` yet.
