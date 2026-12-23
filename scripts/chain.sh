#!/usr/bin/env bash
# chain — the maintainer-facing enforced sequence (arch-polyglot-csharp-microservices.md §8.3):
#   1. primebrick standards → 2. build → 3. test  (harness conformance joins per-surface)
# Topology-agnostic: the standards tool is the sibling checkout (lane or machine,
# same relative shape) — never a hardcoded /ws path (lane-isolation doctrine 2026-12-23).
# Canonical execution is inside the pinned dev container — see AGENTS.md.
set -euo pipefail

REPO_NAME="$(basename "$PWD")"
echo "== chain: ${REPO_NAME}"

echo "-- step 1/3 standards"
dotnet run --project "$(dirname "$PWD")/primebrick-v3-sdk-cs/tools/PrimeBrick.Standards" -- "$PWD"

echo "-- step 2/3 build"
dotnet restore --locked-mode
dotnet build --no-restore --nologo

echo "-- step 3/3 test"
dotnet test --nologo

echo "== chain GREEN: ${REPO_NAME}"
