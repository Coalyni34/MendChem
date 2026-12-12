namespace MendChem.Core.Elements;

public sealed class Isotope
{
    public int Z { get; }
    public int Neutrons { get; }
    public int MassNumber => Z + Neutrons;
    public decimal ExactMass { get; }
    public double NaturalAbundance { get; }
    public bool IsStable { get; }    
    public Isotope(
        int Z,
        int Neutrons,
        decimal ExactMass,
        double NaturalAbundance,
        bool IsStable)
    {
        if (Z < 1 || Z > 118) throw new ArgumentOutOfRangeException(nameof(Z), "Z must be in range [1..118].");
        if (Neutrons < 0) throw new ArgumentOutOfRangeException(nameof(Neutrons), "Neutrons count must be non-negative.");
        if (ExactMass <= 0m) throw new ArgumentOutOfRangeException(nameof(ExactMass), "ExactMass must be larger than 0.");
        if (NaturalAbundance < 0 || NaturalAbundance > 1) throw new ArgumentOutOfRangeException(nameof(NaturalAbundance), "NaturalAbundance must be in range [0..1].");
        
        this.Z = Z;
        this.Neutrons = Neutrons;
        this.ExactMass = ExactMass;
        this.NaturalAbundance = NaturalAbundance;
        this.IsStable = IsStable;
    }
}