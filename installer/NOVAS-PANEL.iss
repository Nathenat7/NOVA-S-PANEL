; Installateur NOVA'S PANEL — Inno Setup
#define MyAppName "NOVA'S PANEL"
#define MyAppVersion "1.3.0"
#define MyAppPublisher "Nathan"
#define MyAppExeName "NOVAS-PANEL.exe"

[Setup]
AppId={{8F3A2C41-7B6D-4E9A-A1C2-NOVASPANEL130}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\NOVAS-PANEL
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=..\publish-installer
OutputBaseFilename=NOVAS-PANEL-Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "french"; MessagesFile: "compiler:Languages\French.isl"

[Tasks]
Name: "desktopicon"; Description: "Créer un raccourci sur le Bureau"; GroupDescription: "Raccourcis :"; Flags: checkedonce

[Files]
Source: "..\publish\NOVAS-PANEL.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\publish\nova-logo.webp"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\publish\nova-robot.webp"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Description: "Lancer NOVA'S PANEL"; Flags: nowait postinstall skipifsilent
