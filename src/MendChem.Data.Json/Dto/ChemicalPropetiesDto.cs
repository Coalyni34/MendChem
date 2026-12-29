public sealed class ChemicalPropertiesDto
{
    public decimal? Electronegativity { get; set; }
    public List<int> OxidationStates { get; set; } = new();
    public decimal? CovalentRadius { get; set; }
    public List<decimal> IonizationEnergies { get; set; } = new();
}