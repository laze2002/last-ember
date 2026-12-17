#!/usr/bin/env bash
set -eu
cd "$(dirname "$0")/.."
sdk=dotnet
if [[ -n "${DOTNET_ROOT:-}" ]]; then sdk="$DOTNET_ROOT/dotnet"; fi
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
"$sdk" run --project Checks/Checks.csproj --configuration Release
