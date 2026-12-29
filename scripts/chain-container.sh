#!/usr/bin/env bash
# chain-container.sh — the governed container invocation of scripts/chain.sh.
#
# CS-W63: the chain compiles — obj/bin artifact trees per project, hundreds of
# small files per run. On a Windows bind mount every one of them pays the
# virtiofs wall (measured 2026-12-30: write 380x, delete 200x — a clean build
# cost 48.1s through the mount vs 5.3s native, incremental 17.6s vs 3.7s). The
# artifact trees therefore live in the linux-native named volume
# `primebrick-cs-chain-artifacts` — never in the repo checkout. chain.sh
# enforces the same law in-container (CS_ARTIFACTS_ROOT default): this wrapper
# is the persistence half of the contract, the enforcement half lives inside.
#
# Host-side glue, Windows machine doctrine: resolves its own repo location,
# works identically for the machine checkout and any lane clone. Byte-identical
# across the chain repos — self-locating, never edited per repo.
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "$0")/.." && pwd)"
REPO_NAME="$(basename "$REPO_ROOT")"

# git-bash: pwd -W emits the Windows form (D:/git/primebrick/...) — the form
# docker.exe understands as a mount source. Linux hosts: plain pwd.
if WIN_ROOT="$(cd "$REPO_ROOT" && pwd -W 2>/dev/null)"; then :; else WIN_ROOT="$REPO_ROOT"; fi
WIN_ROOT="${WIN_ROOT%/.}"

case "$WIN_ROOT" in
  D:/git/primebrick/*)
    REL="${WIN_ROOT#D:/git/primebrick/}"
    ;;
  *)
    echo "chain-container: repo outside D:/git/primebrick ($WIN_ROOT) — the canonical machine mounts only that tree; refusing instead of guessing the mount" >&2
    exit 2
    ;;
esac

IMAGE="${REPO_NAME}:dev"
MSYS_NO_PATHCONV=1 docker run --rm   -v "D:/git/primebrick:/ws"   -v primebrick-nuget-cache:/nuget-cache   -v primebrick-cs-chain-artifacts:/cs-artifacts   -e "CS_ARTIFACTS_ROOT=/cs-artifacts/${REPO_NAME}"   -w "/ws/${REL}"   "$IMAGE" bash scripts/chain.sh "$@"
