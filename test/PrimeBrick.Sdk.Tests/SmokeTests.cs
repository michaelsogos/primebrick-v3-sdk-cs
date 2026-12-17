namespace PrimeBrick.Sdk.Tests;

/// <summary>
/// Baseline smoke test — the chain proof on empty scaffold (CS-W00 exit:
/// tests green on baseline). Real internal tests arrive with the first surface
/// slice; conformance judgment NEVER lives here, it lives in the fabric harness.
/// </summary>
public class SmokeTests
{
    [Xunit.Fact]
    public void LibraryAssemblyLoads()
    {
        var assembly = typeof(PrimeBrick.Sdk.Marker).Assembly;
        Xunit.Assert.Equal("PrimeBrick.Sdk", assembly.GetName().Name);
    }
}
