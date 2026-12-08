#!/usr/bin/env bash
# Build (warnings are errors), verify the EF model has no pending migration, and run all tests.
set -euo pipefail
cd "$(dirname "$0")/.."

dotnet tool restore
dotnet build
dotnet ef migrations has-pending-model-changes --project src/VacatureOverview.Api --no-build
dotnet test --no-build
