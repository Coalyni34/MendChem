namespace MendChem.Core.ElectronicStructure;

public sealed class Orbital
{
    public int ElectronCount { get; }
    public bool IsEmpty => ElectronCount == 0;
    public bool IsHalfFilled => ElectronCount == 1;
    public bool IsFull => ElectronCount == 2;

    public Orbital(int ElectronCount)
    {
        if (ElectronCount < 0 || ElectronCount > 2) throw new ArgumentOutOfRangeException(nameof(ElectronCount), "ElectronCount must be in range [0..2]."); 

        this.ElectronCount = ElectronCount;
    }
}