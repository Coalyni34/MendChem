namespace MendChem.Data.Json.Dto;

public sealed class IsotopeDto
{
    public int Neutrons { get; set; }
    public decimal ExactMass { get; set; }
    public double NaturalAbundance { get; set; }
    public bool IsStable { get; set; }
}