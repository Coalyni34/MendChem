using MendChem.Data.Json;
using Xunit;

namespace MendChem.Core.Tests;

public class JsonElementSourceTests
{
    [Fact]
    public void ReadElementsJsonFile()
    {
        var source = new JsonElementSource("data/elements.json");
        var dtos = source.LoadElements();
        Assert.Equal(4, dtos.Count);
    }
}