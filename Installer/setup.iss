[Setup]
AppName=Sistema de Facturación MULTICAPA
AppVersion=1.0.0
AppPublisher=Pascual Bravo
AppPublisherURL=https://www.pascualbravo.edu.co
AppSupportURL=https://www.pascualbravo.edu.co
AppUpdatesURL=https://www.pascualbravo.edu.co
DefaultDirName={pf}\SistemaFacturacion
DefaultGroupName=Sistema de Facturación
OutputDir=.\Output
OutputBaseFilename=SistemaFacturacion_Setup_1.0.0
Compression=lzma
SolidCompression=yes
PrivilegesRequired=admin
UninstallDisplayIcon={app}\Presentacion.exe
WizardStyle=modern

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Sistema de Facturación"; Filename: "{app}\Presentacion.exe"; WorkingDir: "{app}"; IconFileName: "{app}\Presentacion.exe"; IconIndex: 0
Name: "{commondesktop}\Sistema de Facturación"; Filename: "{app}\Presentacion.exe"; WorkingDir: "{app}"; IconFileName: "{app}\Presentacion.exe"; IconIndex: 0

[Run]
Filename: "{app}\Presentacion.exe"; Description: "Iniciar Sistema de Facturación"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: dirifempty; Name: "{app}"