namespace MendChem.Core.ElectronicStructure;

public sealed class ElectronConfiguration
{
    public IReadOnlyList<Subshell> Subshells { get; }

    public ElectronConfiguration(IReadOnlyList<Subshell> Subshells)
    {
        if (Subshells is null) throw new ArgumentNullException(nameof(Subshells));

        var duplicate = Subshells.GroupBy(s => (s.PrincipalNumber, s.Type)).FirstOrDefault(g => g.Count() > 1);

        if (duplicate is not null) throw new ArgumentException($"Duplicate subshell: n={duplicate.Key.PrincipalNumber}, type={duplicate.Key.Type}.", nameof(Subshells));

        this.Subshells = Subshells.ToArray();
    }

    public Subshell? GetSubshell(int n, SubshellType type)
    {
        return Subshells.FirstOrDefault(s => s.PrincipalNumber == n && s.Type == type);
    }

    public IReadOnlyList<Subshell> OrderedByN()
    {
        return Subshells.OrderBy(s => s.PrincipalNumber).ThenBy(s => (int)s.Type).ToArray();
    }

    public IReadOnlyList<Subshell> OrderedByFilling()
    {
        return Subshells.OrderBy(s => s.NPlusL).ThenBy(s => s.PrincipalNumber).ToArray();
    }

    public int TotalElectrons => Subshells.Sum(s => s.Orbitals.Sum(o => o.ElectronCount));
    
    public int ValenceElectrons
    {
        get
        {
            if (Subshells.Count == 0) return 0;

            var maxN = Subshells.Max(s => s.PrincipalNumber);
            return Subshells.Where(s => s.PrincipalNumber == maxN).Sum(s => s.Orbitals.Sum(o => o.ElectronCount));
        }        
    }

    public override string ToString()
    {
        return string.Join(" ", OrderedByN().Select(s =>
        $"{s.PrincipalNumber}{s.Type.ToString().ToLower()}{s.Orbitals.Sum(o => o.ElectronCount)}"));
    }
}