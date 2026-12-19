; SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
; Copyright (c) 2026 Costas Kirgoussios
; Inno Setup 7 installer script for AHP Workbench (self-contained .NET 11 Windows desktop app).

#ifndef AppVersion
  #define AppVersion "0.1.0"
#endif

#ifndef AppNumericVersion
  #define AppNumericVersion "0.1.0.0"
#endif

#ifndef TargetRid
  #define TargetRid "win-x64"
#endif

#ifndef PublishDir
  #define PublishDir "..\..\artifacts\publish\" + TargetRid
#endif

#ifndef OutputDir
  #define OutputDir "..\..\artifacts\installers"
#endif

#if TargetRid == "win-arm64"
  #define ArchLabel "ARM64"
  #define ArchAllowed "arm64"
  #define ArchInstallMode "arm64"
#elif TargetRid == "win-x64"
  #define ArchLabel "x64"
  #define ArchAllowed "x64compatible"
  #define ArchInstallMode "x64compatible"
#else
  #error "Unsupported TargetRid: expected win-x64 or win-arm64."
#endif

#define AppName "AHP Workbench"
#define AppExeName "Ahp.Desktop.exe"
#define AppPublisher "Costas Kirgoussios"
#define AppUrl "https://github.com/ckir/analytic-hierarchy-process"

[Setup]
AppId={{7D8F2A91-4E6B-4C3A-9B15-8E2F4A7C6D01}
AppName={#AppName}
AppVerName={#AppName} {#AppVersion}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL={#AppUrl}
AppSupportURL={#AppUrl}/issues
AppUpdatesURL={#AppUrl}/releases
AppCopyright=Copyright (c) 2026 Costas Kirgoussios
VersionInfoVersion={#AppNumericVersion}
VersionInfoProductName={#AppName}
VersionInfoProductVersion={#AppVersion}
VersionInfoCompany={#AppPublisher}
SetupArchitecture=x64
ArchitecturesAllowed={#ArchAllowed}
ArchitecturesInstallIn64BitMode={#ArchInstallMode}
MinVersion=10.0.17763
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=auto
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog commandline
WizardStyle=modern dynamic
WizardImageFile=Assets\WizardImage.png
WizardImageFileDynamicDark=Assets\WizardImage.png
WizardSmallImageFile=Assets\WizardSmallImage.png
WizardSmallImageFileDynamicDark=Assets\WizardSmallImage.png
SetupIconFile=..\..\src\Ahp.Desktop\Assets\AhpWorkbench.ico
UninstallDisplayIcon={app}\{#AppExeName}
UninstallDisplayName={#AppName} {#AppVersion} ({#ArchLabel})
LicenseFile=..\..\LICENSE
Compression=lzma2/max
SolidCompression=yes
OutputDir={#OutputDir}
OutputBaseFilename=AhpWorkbench-{#AppVersion}-{#TargetRid}-setup
ShowLanguageDialog=auto
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "czech"; MessagesFile: "compiler:Languages\Czech.isl"
Name: "german"; MessagesFile: "compiler:Languages\German.isl"
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "french"; MessagesFile: "compiler:Languages\French.isl"
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"
Name: "korean"; MessagesFile: "compiler:Languages\Korean.isl"
Name: "polish"; MessagesFile: "compiler:Languages\Polish.isl"
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"
Name: "chinesetraditional"; MessagesFile: "compiler:Languages\ChineseTraditional.isl"
Name: "greek"; MessagesFile: "Languages\Greek.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\..\THIRD-PARTY-NOTICES.md"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(AppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
