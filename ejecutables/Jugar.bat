@echo off
set "ROOT_DIR=%~dp0.."
set "EXE_REL=%ROOT_DIR%\ejercicio-final-ventana\bin\Release\net8.0-windows\RpgVentana.exe"
set "EXE_DBG=%ROOT_DIR%\ejercicio-final-ventana\bin\Debug\net8.0-windows\RpgVentana.exe"

if exist "%EXE_REL%" (
    start "" "%EXE_REL%"
    exit /b 0
)
if exist "%EXE_DBG%" (
    start "" "%EXE_DBG%"
    exit /b 0
)

where dotnet >nul 2>&1
if errorlevel 1 (
    if exist "C:\Program Files\dotnet\dotnet.exe" set "PATH=%PATH%;C:\Program Files\dotnet"
)
echo Preparando primera compilacion...
dotnet build "%ROOT_DIR%\ejercicio-final-ventana\RpgVentana.csproj" -c Release --nologo
if errorlevel 1 (
    pause
    exit /b 1
)
start "" "%EXE_REL%"
