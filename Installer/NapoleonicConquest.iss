#ifndef AppVersion
  #define AppVersion "0.1.0-alpha"
#endif

#define AppName "Napoleonic Conquest"
#define AppExeName "NapoleonicConquest.exe"

[Setup]
AppId={{A1B3C5D7-9E21-4F60-8A13-1800C0NQUEST}}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=Napoleonic Conquest
DefaultDirName={localappdata}\Programs\Napoleonic Conquest
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
UninstallDisplayIcon={app}\{#AppExeName}
OutputDir=..\build\installer
OutputBaseFilename=NapoleonicConquest-Setup-{#AppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupLogging=yes
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
Source: "..\build\windows\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "Launch {#AppName}"; Flags: nowait postinstall skipifsilent
