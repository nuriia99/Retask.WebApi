#!/usr/bin/env bash
set -euo pipefail

dotnet ef database update \
  --project "4. Retask.Infrastructure/Retask.Infrastructure.csproj" \
  --startup-project "1. Retask.WebApi/Retask.WebApi.csproj" \
  "$@"
