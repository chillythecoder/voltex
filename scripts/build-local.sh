#!/usr/bin/env bash
set -euo pipefail
dotnet restore Voltex.sln
dotnet build Voltex.sln -c Release
