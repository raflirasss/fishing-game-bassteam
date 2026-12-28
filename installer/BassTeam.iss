; Installer for Bass Team. Installs for the current user only, so no administrator is needed.
;
; 1. In Unity: Bass Team > Build Windows
; 2. Open this file in Inno Setup 6 and choose Build > Compile
; Result: installer\Output\BassTeam-Setup.exe

#define GameName "Bass Team"
#define GameExe "BassTeam.exe"
#define GameVersion "1.0"
#define BuildFolder "..\Build\Windows"

[Setup]
; The AppId tells Windows that a newer setup belongs to the same game. Never change it.
AppId={{8F3B1C52-6D0E-4B7A-9A41-2E5C7D90BA55}
AppName={#GameName}
AppVersion={#GameVersion}
AppPublisher={#GameName}
DefaultDirName={localappdata}\Programs\{#GameName}
DisableProgramGroupPage=yes
DisableDirPage=yes
DisableReadyPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=Output
OutputBaseFilename=BassTeam-Setup
SetupIconFile=BassTeam.ico
UninstallDisplayIcon={app}\{#GameExe}
UninstallDisplayName={#GameName}
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
CloseApplications=yes

[Files]
Source: "{#BuildFolder}\*"; DestDir: "{app}"; Excludes: "*DoNotShip*,*BackUpThisFolder*"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{userdesktop}\{#GameName}"; Filename: "{app}\{#GameExe}"; WorkingDir: "{app}"
Name: "{userprograms}\{#GameName}"; Filename: "{app}\{#GameExe}"; WorkingDir: "{app}"

[Run]
Filename: "{app}\{#GameExe}"; Description: "Play {#GameName}"; Flags: nowait postinstall skipifsilent
