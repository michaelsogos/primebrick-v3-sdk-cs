#!/usr/bin/env bash
# chain — the maintainer-facing enforced sequence (arch-polyglot-csharp-microservices.md §8.3):
#   1. primebrick standards → 2. build → 3. test  (harness conformance joins per-surface)
# Topology-agnostic: the standards tool is the sibling checkout (lane or machine,
# same relative shape) — never a hardcoded /ws path (lane-isolation doctrine 2026-12-23).
# Canonical execution is inside the pinned dev container — see AGENTS.md.
set -euo pipefail

REPO_NAME="$(basename "$PWD")"
echo "== chain: ${REPO_NAME}"

# Artifact-root law (CS-W63): inside a container the obj/bin trees must NEVER be
# the repo checkout — through a Windows bind mount every artifact write pays the
# virtiofs wall (measured 2026-12-30: write 380x, delete 200x, incremental build
# 17.6s through the mount vs 3.7s native). The governed entrypoint
# scripts/chain-container.sh passes CS_ARTIFACTS_ROOT explicitly; this default is
# the enforcement half — any invocation inside docker is native-artifact by
# construction, even a hand-written one. Host execution (never canonical) keeps
# the MSBuild default.
if [ -f /.dockerenv ] && [ -z "${CS_ARTIFACTS_ROOT:-}" ]; then
  export CS_ARTIFACTS_ROOT="/cs-artifacts/${REPO_NAME}"
fi

echo "-- step 1/3 standards"
dotnet run --project "$(dirname "$PWD")/primebrick-v3-sdk-cs/tools/PrimeBrick.Standards" -- "$PWD"

echo "-- step 2/3 build"
dotnet restore --locked-mode
dotnet build --no-restore --nologo

echo "-- step 3/3 test"
dotnet test --nologo

echo "== chain GREEN: ${REPO_NAME}"
