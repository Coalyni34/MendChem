namespace MendChem.Core.ElectronicStructure;

public static class AnomalyTable
{
    private static readonly IReadOnlyDictionary<int, IReadOnlyList<AnomalyMove>> Moves = new Dictionary<int, IReadOnlyList<AnomalyMove>>
    {
        [24] = new[]
        {
            new AnomalyMove(4, SubshellType.S, 3, SubshellType.D, 1)            
        },     
        [29] = new[]
        {
            new AnomalyMove(4, SubshellType.S, 3, SubshellType.D, 1)
        },
        [46] = new[]
        {
            new AnomalyMove(5, SubshellType.S, 4, SubshellType.D, 2)
        }
    };
    public static bool TryGet(int Z, out IReadOnlyList<AnomalyMove> moves)
    {
        return Moves.TryGetValue(Z, out moves);
    }
}