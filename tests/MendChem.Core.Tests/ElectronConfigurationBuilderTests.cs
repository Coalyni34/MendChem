using MendChem.Core.ElectronicStructure;

namespace MendChem.Core.Tests;

public class ElectronConfigurationBuilderTests
{
    [Fact]
    public void Carbon_ReturnsCorrectConfiguration()
    {
        var builder = new ElectronConfigurationBuilder();
        var result = builder.Build(6);
        Assert.Equal("1s2 2s2 2p2", result.Configuration.ToString());
    }

    [Fact]
    public void Chromium_AppliesAnomaly()
    {
        var builder = new ElectronConfigurationBuilder();
        var result = builder.Build(24);
        Assert.Equal("1s2 2s2 2p6 3s2 3p6 3d5 4s1", result.Configuration.ToString());
    }
}