#!/usr/bin/env sh
set -eu
repository_root=$(CDPATH= cd -- "$(dirname -- "$0")/.." && pwd)
cd "$repository_root"

dotnet restore Serengeti.slnx --locked-mode
dotnet format Serengeti.slnx --verify-no-changes --no-restore
dotnet build Serengeti.slnx --configuration Release --no-restore
dotnet test --project tests/UnitTests/UnitTests.csproj --configuration Release --no-build --no-restore
dotnet test --project tests/IntegrationTests/IntegrationTests.csproj --configuration Release --no-build --no-restore
