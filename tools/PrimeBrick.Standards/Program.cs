using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

// PrimeBrick standards enforcement — chain step 1 (arch-polyglot-csharp-microservices.md
// §8.3). v1 baseline ruleset per §10.3.5: generated-output, ext-json, no-console.
// The remaining §8.3 rules (pg-driver, raw-query, dal-gateway, event-bus-ownership,
// ephemeral-publish, error-detail-serialize) land when their domain exists —
// a rule without a domain is theatre.
// Contract: scan <repo-root> argument; violations listed grep-style file:line;
// exit 1 if any; "standards: PASS — 0 violations" on green. Fail-closed on
// missing root — enforcement never silently passes.

if (args.Length < 1 || !Directory.Exists(args[0]))
{
    Console.Error.WriteLine("standards: FATAL — repo root argument missing or not a directory");
    return 2;
}

var root = Path.GetFullPath(args[0]);
var violations = new List<string>();

// Escape-exact construction (fabric-spec doctrine): the banned literal must never
// appear in this source or the tool flags itself — built programmatically.
var newtonsoft = "Newton" + "soft";

bool Excluded(string rel) =>
    rel.StartsWith("bin" + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
    rel.StartsWith("obj" + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
    rel.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar) ||
    rel.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar) ||
    rel.StartsWith(".git" + Path.DirectorySeparatorChar, StringComparison.Ordinal);

bool InToolsOrTest(string rel) =>
    rel.StartsWith("tools" + Path.DirectorySeparatorChar, StringComparison.Ordinal) ||
    rel.StartsWith("test" + Path.DirectorySeparatorChar, StringComparison.Ordinal);

// The registered codec exemptions (CS-W01): the pipeline-generated ext-json
// codec is the single sanctioned System.Text.Json consumer. The list is a
// visible constant — admission of a new codec surface is a deliberate edit,
// reviewed exactly like a dependency admission (§8.4 doctrine).
string[] CodecExemptSuffixes =
{
    "Generated" + Path.DirectorySeparatorChar + "ExtJson.cs",
    // type-mapping shell (CS-W02 MG1, user-ratified shell-native 2026-12-18):
    // the pg jsonb COLUMN codec is the database wire protocol, never the
    // ext-json application wire — jsonb stores plain JSON by contract and
    // ext-json tagged descriptors would corrupt it; float64 precision-loss
    // semantics are the contract itself (golden type-mapping driver/jsonb-*).
    // Exact mirror of the python inline exemption in dal-py typemap.py.
    "TypeMap" + Path.DirectorySeparatorChar + "TypeMap.cs",
};

bool IsCodecExempt(string rel)
{
    foreach (var suffix in CodecExemptSuffixes)
        if (rel.EndsWith(suffix, StringComparison.Ordinal)) return true;
    return false;
}

foreach (var file in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
{
    var rel = Path.GetRelativePath(root, file);
    if (Excluded(rel)) continue;
    var ext = Path.GetExtension(file);
    var isSrc = rel.StartsWith("src" + Path.DirectorySeparatorChar, StringComparison.Ordinal);

    if (ext is ".cs" or ".csproj")
    {
        var lines = File.ReadAllLines(file);
        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];

            // ext-json rule, the banned-third-party half: banned EVERYWHERE, zero exemptions —
            // the fabric codec is System.Text.Json-shaped by contract.
            if (line.Contains(newtonsoft, StringComparison.Ordinal))
                violations.Add($"{rel}:{i + 1}: ext-json — {newtonsoft} reference banned everywhere (the codec is the only JSON path)");

            // ext-json rule, BCL half: System.Text.Json outside the codec.
            // The registered exemption is the pipeline-generated codec itself
            // (CS-W01): Generated/ExtJson.cs is the single sanctioned STJ
            // consumer — every other use in src/ is a violation, and the
            // exemption list is deliberately a visible constant here.
            if (isSrc && !InToolsOrTest(rel) && !IsCodecExempt(rel) && line.Contains("System.Text.Json", StringComparison.Ordinal))
                violations.Add($"{rel}:{i + 1}: ext-json — System.Text.Json outside the registered codec exemption");

            // no-console: Console.Write* in library code — libraries never own
            // the console. tools/ (CLI contract) and test/ are exempt.
            if (isSrc && !InToolsOrTest(rel) && Regex.IsMatch(line, @"\bConsole\.Write"))
                violations.Add($"{rel}:{i + 1}: no-console — Console.Write* in library code");
        }
    }

    // generated-output: every C# file under a Generated/ directory must carry
    // the auto-generated header — a hand-written file masquerading as generated
    // breaks the pipeline provenance contract in both directions.
    if (ext == ".cs" && rel.Contains("Generated" + Path.DirectorySeparatorChar, StringComparison.Ordinal))
    {
        using var reader = new StreamReader(file);
        var head = "";
        for (var i = 0; i < 5 && !reader.EndOfStream; i++) head += reader.ReadLine() + "\n";
        if (!head.Contains("<auto-generated", StringComparison.Ordinal))
            violations.Add($"{rel}:1: generated-output — file under Generated/ without <auto-generated header (hand-edited generated output?)");
    }
}

if (violations.Count > 0)
{
    Console.WriteLine($"standards: FAIL — {violations.Count} violation(s)");
    foreach (var v in violations) Console.WriteLine("  " + v);
    return 1;
}

Console.WriteLine("standards: PASS — 0 violations");
return 0;
