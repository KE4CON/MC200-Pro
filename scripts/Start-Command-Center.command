#!/bin/bash
# Mac: double-click this file in Finder to build and start the MC-200 Command Center.
# For testing only, until the program has a proper installer. Needs the .NET 10 SDK.
cd "$(dirname "$0")/.." || exit 1
echo "Building the MC-200 Command Center. The first time takes about a minute..."
if ! dotnet build src/MC200.App/MC200.App.csproj -c Release -nologo -v quiet; then
  echo
  echo "The build did not work. Copy the lines above into the chat with Claude."
  read -r -p "Press Return to close this window."
  exit 1
fi
echo "Starting. Leave this window open while the program runs."
"src/MC200.App/bin/Release/net10.0/MC200"
