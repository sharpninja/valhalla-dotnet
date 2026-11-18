using Xunit;

namespace SharpNinja.Valhalla.Generation.Tests.Tooling;

public sealed class L48PeakProbeContractTests
{
    [Fact]
    public void L48PeakMemoryProgram_DoesNotPreCreateTilesOutputDirectory()
    {
        string root = RepositoryRoot.Find();
        string path = Path.Combine(root, "build", "L48PeakMemoryProgram.cs");
        Assert.True(File.Exists(path), $"Missing L48 probe program: {path}");
        string source = File.ReadAllText(path);

        Assert.Contains("Directory.CreateDirectory(work)", source, StringComparison.Ordinal);
        Assert.DoesNotContain(
            "Directory.CreateDirectory(tiles)",
            source,
            StringComparison.Ordinal);
    }
}
