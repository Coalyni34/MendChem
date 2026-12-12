using MendChem.Core.ElectronicStructure;

namespace MendChem.Core.Elements;

public class ChemicalElement
{
    public int Z { get; }
    public string Symbol { get; }
    public string Name { get; }
    public ElementCategory Category { get; }
    public ElectronConfiguration Configuration { get; }
    public IReadOnlyList<Isotope> Isotopes { get; }
    public ChemicalProperties ChemicalProperties { get; }
    public PhysicalProperties PhysicalProperties { get; }
    public decimal TabulatedMass { get; }
    public decimal AverageAtomicMass => CalculateAverageAtomicMass(TabulatedMass, Isotopes);

    public ChemicalElement(
    int Z,
    string Symbol,
    string Name,
    ElementCategory Category,
    ElectronConfiguration Configuration,
    IReadOnlyList<Isotope> Isotopes,
    ChemicalProperties ChemicalProperties,
    PhysicalProperties PhysicalProperties,
    decimal TabulatedMass)
    {
        if (Z < 1 || Z > 118)
            throw new ArgumentOutOfRangeException(nameof(Z), "Z must be in range [1..118].");

        if (string.IsNullOrEmpty(Symbol) || Symbol.Length > 2)
            throw new ArgumentException("Symbol must be 1 or 2 letters.", nameof(Symbol));

        if (string.IsNullOrEmpty(Name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(Name));

        if (Configuration is null)
            throw new ArgumentNullException(nameof(Configuration));

        if (Isotopes is null)
            throw new ArgumentNullException(nameof(Isotopes));

        if (ChemicalProperties is null)
            throw new ArgumentNullException(nameof(ChemicalProperties));

        if (PhysicalProperties is null)
            throw new ArgumentNullException(nameof(PhysicalProperties));

        this.Z = Z;
        this.Symbol = Symbol;
        this.Name = Name;
        this.Category = Category;
        this.Configuration = Configuration;
        this.Isotopes = Isotopes;
        this.ChemicalProperties = ChemicalProperties;
        this.PhysicalProperties = PhysicalProperties;
        this.TabulatedMass = TabulatedMass;
    }

    private static decimal CalculateAverageAtomicMass(
        decimal tabulatedMass,
        IReadOnlyList<Isotope> isotopes)
    {
        if (isotopes.Count == 0)
            return tabulatedMass;

        var totalAbundance = isotopes.Sum(i => (decimal)i.NaturalAbundance);
        if (totalAbundance == 0m)
            return tabulatedMass;

        var weightedSum = isotopes.Sum(i => i.ExactMass * (decimal)i.NaturalAbundance);
        return weightedSum / totalAbundance;
    }
}