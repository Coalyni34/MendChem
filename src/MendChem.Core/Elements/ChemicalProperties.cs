namespace MendChem.Core.Elements;

public sealed class ChemicalProperties
{
    public decimal? Electronegativity { get; }
    public IReadOnlyList<int> OxidationStates { get; }
    public decimal? CovalentRadius { get; }
    public IReadOnlyList<decimal> IonizationEnergies { get; }
    public ChemicalProperties(
        decimal? Electronegativity,
        IReadOnlyList<int> OxidationStates,
        decimal? CovalentRadius,
        IReadOnlyList<decimal> IonizationEnergies
        )
    {
        if (OxidationStates is null) throw new ArgumentNullException(nameof(OxidationStates));
        if (IonizationEnergies is null) throw new ArgumentNullException(nameof(IonizationEnergies));
        if (CovalentRadius is <= 0) throw new ArgumentOutOfRangeException(nameof(CovalentRadius), "CovalentRadius must be larger than 0.");

        this.Electronegativity = Electronegativity;
        this.OxidationStates = OxidationStates.ToArray();
        this.CovalentRadius = CovalentRadius;
        this.IonizationEnergies = IonizationEnergies.ToArray();
    }
}