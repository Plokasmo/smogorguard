#define MyAppName "Smogorguard"
#define MyAppVersion "0.1.0"
#define MyAppPublisher "Smogorguard Contributors"
#define MyAppExeName "Smogorguard.App.exe"
#define MySourceDir "..\artifacts\installer-payload\Smogorguard-win-x64"

[Setup]
AppId={{BCA9B3E7-1592-42F1-A1C5-951F312513D2}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\Smogorguard
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=..\artifacts
OutputBaseFilename=Smogorguard-Setup-win-x64
Compression=lzma
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
Source: "{#MySourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{userdesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch {#MyAppName}"; Flags: nowait postinstall skipifsilent

[Code]
function FileExistsInProgramFiles(FileName: string): Boolean;
begin
  Result :=
    FileExists(ExpandConstant('{autopf}\WireGuard\' + FileName)) or
    FileExists(ExpandConstant('{autopf32}\WireGuard\' + FileName));
end;

function IsWireGuardInstalled(): Boolean;
begin
  Result := FileExistsInProgramFiles('wireguard.exe');
end;

function InitializeSetup(): Boolean;
begin
  Result := True;

  if not IsWireGuardInstalled() then
  begin
    MsgBox(
      'WireGuard for Windows was not found. Smogorguard will still install and launch because this package is self-contained, but VPN actions will remain disabled until WireGuard is installed.' + #13#10 + #13#10 +
      'This early installer does not install WireGuard yet. Future installer work must ask clearly before installing WireGuard or running elevated dependency actions.',
      mbInformation,
      MB_OK);
  end;
end;
