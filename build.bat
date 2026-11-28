@echo off
chcp 65001 >nul
title Compilando OpenChestForToken By denisaurio
cd /d "%~dp0"

where dotnet >nul 2>nul
if errorlevel 1 (
  echo No está instalado el SDK de .NET 10.
  echo Descárgalo aquí: https://dotnet.microsoft.com/download/dotnet/10.0  ^("SDK de .NET", Windows x64^)
  echo Luego vuelve a ejecutar build.bat.
  pause
  exit /b 1
)

echo Compilando (1 o 2 minutos la primera vez)...
dotnet publish src\ChestCounter\ChestCounter.csproj -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:EnableCompressionInSingleFile=true -p:DebugType=none -o dist
if errorlevel 1 (
  echo.
  echo La compilación falló. Mira el mensaje anterior.
  pause
  exit /b 1
)

echo.
echo Listo. El archivo a compartir: %~dp0dist\OpenChestForToken By denisaurio.exe
explorer dist
pause
