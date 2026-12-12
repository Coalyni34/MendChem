namespace MendChem.Core.ElectronicStructure;

public sealed class ElectronConfigurationBuilder
{
    private static readonly IReadOnlyList<(int N, SubshellType Type)> FillingOrder = GenerateFillingOrder();

    public BuildResult Build(int Z)
    {
        if (Z < 1 || Z > 118) throw new ArgumentOutOfRangeException(nameof(Z), "Z must be in range [1...118]");

        var subshells = new List<Subshell>();
        var steps = new List<FillingStep>();
        int remaining = Z;

        foreach (var (n, type) in FillingOrder)
        {
            if (remaining == 0)
                break;

            var l = Subshell.AzimuthalQuantumNumber(type);
            var maxCapacity = 2 * (2 * l + 1);

            var toAdd = Math.Min(remaining, maxCapacity);

            var subshell = BuildSubshell(n, type, toAdd);
            subshells.Add(subshell);

            var fillingStep = new FillingStep(n, toAdd, type, FillingReason.Klechkovsky);
            steps.Add(fillingStep);

            remaining -= toAdd;            
        }

        if (AnomalyTable.TryGet(Z, out var moves))
        {
            foreach(var move in moves)
            {
                int fromIndex = subshells.FindIndex(s => s.PrincipalNumber == move.FromN && s.Type == move.FromType);
                int toIndex = subshells.FindIndex(s => s.PrincipalNumber == move.ToN && s.Type == move.ToType);

                if (fromIndex != -1 && toIndex != -1)
                {
                    var fromSubshell = subshells[fromIndex];
                    var toSubshell = subshells[toIndex];

                    int fromElectrons = fromSubshell.Orbitals.Sum(o => o.ElectronCount);
                    int toElectrons = toSubshell.Orbitals.Sum(o => o.ElectronCount);

                    int newFromElectrons = fromElectrons - move.Electrons;
                    int newToElectrons = toElectrons + move.Electrons;

                    var newFromSubshell = BuildSubshell(move.FromN, move.FromType, newFromElectrons);
                    var newToSubshell = BuildSubshell(move.ToN, move.ToType, newToElectrons);

                    subshells[fromIndex] = newFromSubshell;
                    subshells[toIndex] = newToSubshell;

                    steps.Add(new FillingStep(move.FromN, -move.Electrons, move.FromType, FillingReason.Anomaly));
                    steps.Add(new FillingStep(move.ToN, move.Electrons, move.ToType, FillingReason.Anomaly));
                }
                else
                {
                    throw new InvalidOperationException(
                        $"Anomaly move for Z={Z} references missing subshells: " +
                        $"from ({move.FromN}{move.FromType}) to ({move.ToN}{move.ToType}).");
                }
            }
        }

        var configuration = new ElectronConfiguration(subshells);       
        return new BuildResult(configuration, steps);
    }

    private static IReadOnlyList<(int N, SubshellType Type)> GenerateFillingOrder()
    {
        var list = new List<(int N, SubshellType Type)>();

        for (int n = 1; n <= 7; n++)
        {
            foreach (SubshellType type in Enum.GetValues<SubshellType>())
            {
                int l = Subshell.AzimuthalQuantumNumber(type);

                if (l < n)
                {
                    list.Add((n, type));
                }
            }
        }

        return list.OrderBy(x => x.N + Subshell.AzimuthalQuantumNumber(x.Type))
        .ThenBy(x => x.N)
        .ToArray();
    }

    private static Subshell BuildSubshell(int n, SubshellType type, int electrons)
    {
        var orbitals = ApplyHund(type, electrons);
        return new Subshell(n, type, orbitals);
    }

    private static IReadOnlyList<Orbital> ApplyHund(SubshellType type, int electrons)
    {        
        int l = Subshell.AzimuthalQuantumNumber(type);
        int orbitalCount = 2 * l + 1;

        if (electrons > 2 * orbitalCount)
            throw new ArgumentOutOfRangeException(nameof(electrons), "Too many electrons for this subshell.");

        int[] counts = new int[orbitalCount];
     
        while (electrons > 0)
        {
            for (int i = 0; i < orbitalCount && electrons > 0; i++)
            {
                if (counts[i] < 2)
                {
                    counts[i]++;
                    electrons--;
                }
            }
        }

        var orbitals = new List<Orbital>(orbitalCount);
        for (int i = 0; i < orbitalCount; i++)
        {
            orbitals.Add(new Orbital(counts[i]));
        }
        return orbitals;
    }
}