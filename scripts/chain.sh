#!/usr/bin/env bash
# chain — the maintainer-facing enforced sequence (arch-polyglot-csharp-microservices.md §8.3):
#   1. primebrick standards → 2. build → 3. test  (harness conformance joins per-surface)
# Canonical execution is inside the pinned dev container — see AGENTS.md.
set -euo pipefail

REPO_NAME="$(basename "$PWD")"
echo "== chain: ${REPO_NAME}"

echo "-- step 1/3 standards"
dotnet run --project /ws/primebrick-v3-sdk-cs/tools/PrimeBrick.Standards -- "/ws/${REPO_NAME}"

echo "-- step 2/3 build"
dotnet restore --locked-mode
dotnet build --no-restore --nologo

echo "-- step 3/3 test"
dotnet test --nologo

echo "== chain GREEN: ${REPO_NAME}"
