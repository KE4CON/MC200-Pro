@echo off
rem Windows: double-click this file to build and start the MC-200 Command Center.
rem For testing only, until the program has a proper installer. Needs the .NET 10 SDK.
cd /d "%~dp0.."
echo Building the MC-200 Command Center. The first time takes about a minute...
dotnet build src\MC200.App\MC200.App.csproj -c Release -nologo -v quiet
if errorlevel 1 (
  echo.
  echo The build did not work. Copy the lines above into the chat with Claude.
  pause
  exit /b 1
)
echo Starting. Leave this window open while the program runs.
"src\MC200.App\bin\Release\net10.0\MC200.exe"
