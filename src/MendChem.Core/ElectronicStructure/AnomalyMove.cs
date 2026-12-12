namespace MendChem.Core.ElectronicStructure;

public record AnomalyMove
{
    public int FromN { get; }
    public SubshellType FromType { get; }
    public int ToN { get; }
    public SubshellType ToType { get; }
    public int Electrons { get; }
    public AnomalyMove(int FromN, SubshellType FromType, int ToN, SubshellType ToType, int Electrons)
    {
        if (FromN < 1) throw new ArgumentOutOfRangeException(nameof(FromN), "FromN must be larger than 0");
        if (ToN < 1) throw new ArgumentOutOfRangeException(nameof(ToN), "ToN must be larger than 0");
        if (Electrons < 1) throw new ArgumentOutOfRangeException(nameof(Electrons), "Electrons must be larger than 0");

        this.FromN = FromN;
        this.FromType = FromType;
        this.ToN = ToN;
        this.ToType = ToType;
        this.Electrons = Electrons;
    }    
}