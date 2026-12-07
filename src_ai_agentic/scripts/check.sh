#!/usr/bin/env bash
# The full guardrail for this solution: CI runs exactly this. Run it before committing.
set -euo pipefail
cd "$(dirname "$0")/.."

dotnet tool restore
dotnet build --nologo
dotnet test --nologo --no-build

# A model change without a migration breaks startup, and with it every API test.
dotnet ef migrations has-pending-model-changes \
  --project src/VacancyOverview.Infrastructure \
  --startup-project src/VacancyOverview.Api \
  --no-build

# [Produces("application/json")] on a controller turns ProblemDetails errors into plain application/json.
if grep -rn --include='*.cs' '\[Produces(' src; then
  echo "Remove [Produces(...)]: error responses must stay application/problem+json." >&2
  exit 1
fi

echo "All checks passed."
