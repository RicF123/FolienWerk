#ifndef AppVersion
  #error AppVersion must be supplied by Build-Installer.ps1
#endif

#ifdef TestRoot
  #define SetupId "FolienWerk.InstallerTest"
  #define InstallRoot TestRoot + "\app"
  #define ProgramsRoot TestRoot + "\Programs"
  #define DesktopRoot TestRoot + "\Desktop"
#else
  #define SetupId "FolienWerk"
  #define InstallRoot "{localappdata}\FolienWerk"
  #define ProgramsRoot "{autoprograms}"
  #define DesktopRoot "{autodesktop}"
#endif
#ifndef RepoRoot
  #error RepoRoot must be supplied by Build-Installer.ps1
#endif

[Setup]
AppId={#SetupId}
AppName=FolienWerk
AppVersion={#AppVersion}
AppPublisher=FolienWerk
AppPublisherURL=https://github.com/RicF123/FolienWerk
AppUpdatesURL=https://github.com/RicF123/FolienWerk/releases
DefaultDirName={#InstallRoot}
#ifdef TestRoot
CreateUninstallRegKey=no
#endif
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
MinVersion=10.0
OutputDir={#RepoRoot}\dist
OutputBaseFilename=FolienWerk-Setup-{#AppVersion}
SetupIconFile={#RepoRoot}\assets\FolienWerk.ico
UninstallDisplayIcon={app}\FolienWerk-Start.exe
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
CloseApplications=yes
RestartApplications=no
SetupLogging=yes

[Languages]
Name: "german"; MessagesFile: "compiler:Languages\German.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Desktopverknüpfung anlegen"; GroupDescription: "Verknüpfungen:"; Flags: checkedonce

[Files]
Source: "{#RepoRoot}\dist\Folienwerk-Windows.exe"; DestDir: "{app}\versions\{#AppVersion}"; Flags: ignoreversion
Source: "{#RepoRoot}\dist\Folienwerk-Windows.exe.config"; DestDir: "{app}\versions\{#AppVersion}"; Flags: ignoreversion
Source: "{#RepoRoot}\dist\FolienWerk-Start.exe"; DestDir: "{app}\versions\{#AppVersion}"; Flags: ignoreversion
Source: "{#RepoRoot}\dist\Anleitung.md"; DestDir: "{app}\versions\{#AppVersion}"; Flags: ignoreversion
Source: "{#RepoRoot}\dist\FolienWerk-Start.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{#ProgramsRoot}\FolienWerk"; Filename: "{app}\FolienWerk-Start.exe"; WorkingDir: "{app}"; IconFilename: "{app}\FolienWerk-Start.exe"
Name: "{#DesktopRoot}\FolienWerk"; Filename: "{app}\FolienWerk-Start.exe"; WorkingDir: "{app}"; IconFilename: "{app}\FolienWerk-Start.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\FolienWerk-Start.exe"; Description: "FolienWerk starten"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\current.txt"
Type: files; Name: "{app}\desktop-shortcut.txt"
Type: files; Name: "{app}\check-on-start.txt"

[Code]
function InitializeSetup(): Boolean;
var
  Release: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release) and (Release >= 461808);
  if not Result then
    MsgBox('FolienWerk benötigt Microsoft .NET Framework 4.7.2 oder neuer. Bitte dieses zuerst installieren.', mbError, MB_OK);
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  DesktopChoice: String;
begin
  if CurStep = ssPostInstall then begin
    if not SaveStringToFile(ExpandConstant('{app}\current.txt'), '{#AppVersion}', False) then
      RaiseException('Die aktive Programmversion konnte nicht gespeichert werden.');
    DesktopChoice := '0';
    if WizardIsTaskSelected('desktopicon') then DesktopChoice := '1';
    SaveStringToFile(ExpandConstant('{app}\desktop-shortcut.txt'), DesktopChoice, False);
  end;
end;
