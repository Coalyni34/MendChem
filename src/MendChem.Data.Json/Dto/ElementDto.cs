using MendChem.Core.Elements;
using MendChem.Data.Json.Dto;

public sealed class ElementDto
{
    public int Z { get; set; }
    public string Symbol { get; set; }
    public string Name { get; set; }
    public ElementCategory Category { get; set; }
    public List<IsotopeDto> Isotopes { get; set; } = new();
    public ChemicalPropertiesDto ChemicalProperties { get; set; } = new();
    public PhysicalPropertiesDto PhysicalProperties { get; set; } = new();
    public decimal TabulatedMass { get; set; }
}