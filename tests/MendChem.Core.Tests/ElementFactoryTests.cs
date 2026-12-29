using MendChem.Core.ElectronicStructure;
using MendChem.Data.Json;
using Xunit;

namespace MendChem.Core.Tests;

public class ElementFactoryTests
{
    [Fact]
    public void Create_Carbon_ReturnsCorrectConfiguration()
    {
        var source = new JsonElementSource("data/elements.json");
        var dtos = source.LoadElements();
        var factory = new ElementFactory(new ElectronConfigurationBuilder());

        var carbonDto = dtos.Single(d => d.Z == 6);
        var result = factory.Create(carbonDto);

        Assert.Equal(6, result.Element.Z);
        Assert.Equal("C", result.Element.Symbol);
        Assert.Equal("1s2 2s2 2p2", result.Element.Configuration.ToString());
    }

    [Fact]
    public void Create_Chromium_AppliesAnomaly()
    {
        var source = new JsonElementSource("data/elements.json");
        var dtos = source.LoadElements();
        var factory = new ElementFactory(new ElectronConfigurationBuilder());

        var chromiumDto = dtos.Single(d => d.Z == 24);
        var result = factory.Create(chromiumDto);

        Assert.Equal("1s2 2s2 2p6 3s2 3p6 3d5 4s1", result.Element.Configuration.ToString());
        Assert.Contains(result.Steps, s => s.Reason == FillingReason.Anomaly);
    }
}