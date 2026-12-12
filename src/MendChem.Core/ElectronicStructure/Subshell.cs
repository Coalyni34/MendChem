namespace MendChem.Core.ElectronicStructure;

public sealed class Subshell
{
    public int PrincipalNumber { get; }
    public SubshellType Type { get; }
    public IReadOnlyList<Orbital> Orbitals { get; }

    public Subshell(int PrincipalNumber, SubshellType Type, IReadOnlyList<Orbital> Orbitals)
    {
        if (PrincipalNumber < 1 ) throw new ArgumentOutOfRangeException(nameof(PrincipalNumber), "PrincipalNumber must be >= 1.");
        if (Orbitals is null) throw new ArgumentNullException(nameof(Orbitals));

        var l = AzimuthalQuantumNumber(Type);
        var expected = 2 * l + 1;

        if (Orbitals.Count != expected) throw new ArgumentException($"Subshell type {Type} must have {expected} orbitals, but got {Orbitals.Count}.", nameof(Orbitals));
        
        this.PrincipalNumber = PrincipalNumber;
        this.Type = Type;
        this.Orbitals = Orbitals.ToArray();

    }

    public int NPlusL => PrincipalNumber + AzimuthalQuantumNumber(Type);
    
    public static int AzimuthalQuantumNumber(SubshellType type) => type switch
    {
        SubshellType.S => 0,
        SubshellType.P => 1,
        SubshellType.D => 2,
        SubshellType.F => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(type), "Unknown subshell type.")        
    };
}