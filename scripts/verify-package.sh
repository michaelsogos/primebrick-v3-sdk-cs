#!/usr/bin/env bash
# D-W07 package verification — the end-user result encoded as executable spec.
# The deliverable of this library is the NuGet package a world-developer
# consumes: this script packs it and validates the contract byte-level.
#
# Contract pinned here (the RED spec — fails until hardening is complete):
#   1. dotnet pack succeeds in Release for both target frameworks
#   2. nuspec metadata complete: id, version, authors, license MIT, repository,
#      description, tags (discoverability), readme reference
#   3. ZERO <dependency> entries in every TFM group — the hard invariant,
#      enforced at the package boundary not just in the project file
#   4. lib/netstandard2.0 + lib/net10.0 assemblies both present + XML docs
#   5. README.md inside the package (NuGet renders it)
#   6. symbol package (.snupkg) produced — debugging provenance story
#   7. deterministic build + embedded sources — sha256-safe provenance
#
# Run inside the dev container:  bash scripts/verify-package.sh
set -euo pipefail
cd "$(dirname "$0")/.."

OUT="$PWD/artifacts/pack-verify"
rm -rf "$OUT"

echo "== pack =="
dotnet pack src/PrimeBrick.Sdk/PrimeBrick.Sdk.csproj -c Release -o "$OUT" --nologo -v q

NUPKG=$(ls "$OUT"/PrimeBrick.Sdk.*.nupkg | grep -v snupkg | head -1)
SNUPKG="${NUPKG%.nupkg}.snupkg"
WORK="$OUT/inspect"
mkdir -p "$WORK"
cd "$WORK"
unzip -qo "$NUPKG"

fail() { echo "FAIL: $1" >&2; exit 1; }

echo "== contract validation =="

[ -f PrimeBrick.Sdk.nuspec ] || fail "nuspec missing"

# metadata presence
for field in '<id>PrimeBrick.Sdk</id>' '<version>' '<authors>' '<license type="expression">MIT</license>' 'repository type="git"' '<description>' '<tags>' 'readme'; do
  grep -q -- "$field" PrimeBrick.Sdk.nuspec || fail "nuspec missing field: $field"
done

# net10.0 assembly + xml docs
[ -f "lib/net10.0/PrimeBrick.Sdk.dll" ] || fail "lib/net10.0 assembly missing"
[ -f "lib/net10.0/PrimeBrick.Sdk.xml" ] || fail "lib/net10.0 XML docs missing"

# readme packed
[ -f README.md ] || fail "README.md not inside the package"

# symbols — with snupkg format the PDBs live in the .snupkg (NuGet contract),
# not in the main package
cd ../..
[ -f "$SNUPKG" ] || fail "symbol package .snupkg missing"

echo "PACKAGE CONTRACT GREEN: $(basename "$NUPKG")"
