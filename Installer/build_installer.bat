@echo off
setlocal enabledelayedexpansion

REM ====================================
REM Script de compilación del instalador
REM ====================================

REM Definir rutas
set PROYECTO_PRESENTACION=..\Presentacion\Presentacion.csproj
set PUBLISH_DIR=%~dp0publish
set OUTPUT_DIR=%~dp0Output

REM Limpiar carpetas anteriores
echo [*] Limpiando directorios anteriores...
if exist "%PUBLISH_DIR%" rmdir /s /q "%PUBLISH_DIR%" >nul 2>&1
if exist "%OUTPUT_DIR%" rmdir /s /q "%OUTPUT_DIR%" >nul 2>&1
mkdir "%PUBLISH_DIR%"
mkdir "%OUTPUT_DIR%"

REM Publicar proyecto Presentacion (sin compresión de archivo único)
echo [*] Publicando proyecto Presentacion...
dotnet publish "%PROYECTO_PRESENTACION%" -c Release -r win-x64 -o "%PUBLISH_DIR%"
if %ERRORLEVEL% NEQ 0 (
  echo [!] Error en dotnet publish.
  pause
  exit /b 1
)

REM Buscar ISCC.exe en rutas comunes
echo [*] Buscando Inno Setup Compiler...
set ISCC=
if exist "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" (
  set ISCC=C:\Program Files (x86)\Inno Setup 6\ISCC.exe
) else if exist "C:\Program Files\Inno Setup 6\ISCC.exe" (
  set ISCC=C:\Program Files\Inno Setup 6\ISCC.exe
) else if exist "C:\Program Files (x86)\Inno Setup 5\ISCC.exe" (
  set ISCC=C:\Program Files (x86)\Inno Setup 5\ISCC.exe
)

if "!ISCC!"=="" (
  echo [!] No se encontró ISCC.exe. Instala Inno Setup desde https://jrsoftware.org/isinfo.php
  pause
  exit /b 1
)

echo [+] ISCC encontrado en: !ISCC!

REM Compilar instalador
echo [*] Compilando instalador con Inno Setup...
"!ISCC!" "%~dp0setup.iss"
if %ERRORLEVEL% NEQ 0 (
  echo [!] Error al compilar el instalador.
  pause
  exit /b 1
)

echo.
echo [+] ==== EXITO ====
echo [+] Instalador generado en: %OUTPUT_DIR%\SistemaFacturacion_Setup_1.0.0.exe
echo [+] Archivos publicados en: %PUBLISH_DIR%
echo.
pause