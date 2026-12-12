namespace MendChem.Core.ElectronicStructure;

public sealed class FillingStep
{
    public int PrincipalNumber { get; }
    public int ElectronAdded  { get; }
    public SubshellType Type { get; }
    public FillingReason Reason { get; }

    public FillingStep(int PrincipalNumber, int ElectronAdded, SubshellType Type, FillingReason Reason)
    {
        if (PrincipalNumber < 1) throw new ArgumentOutOfRangeException(nameof(PrincipalNumber), "PrincipalNumber must be equal or larger than 1");

        this.PrincipalNumber = PrincipalNumber;
        this.ElectronAdded = ElectronAdded;
        this.Type = Type;
        this.Reason = Reason;
    }
}