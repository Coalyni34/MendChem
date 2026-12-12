using MendChem.Core.Common;

namespace MendChem.Core.Elements;

public sealed class PhysicalProperties
{
    public decimal? MeltingPoint { get; }
    public decimal? MeltingPointCelsius => MeltingPoint - 273.15m;
    public decimal? BoilingPoint { get; }
    public decimal? BoilingPointCelsius => BoilingPoint - 273.15m;
    public decimal? Density { get; }
    public StateAtSTP StateAtSTP { get; }

    public PhysicalProperties(
        decimal? MeltingPoint,
        decimal? BoilingPoint,
        decimal? Density,
        StateAtSTP StateAtSTP)
    {
        if (MeltingPoint is < 0) throw new ArgumentOutOfRangeException(nameof(MeltingPoint), "MeltingPoint must be non-negative.");
        if (BoilingPoint is < 0) throw new ArgumentOutOfRangeException(nameof(BoilingPoint), "BoilingPoint must be non-negative.");
        if (Density is <= 0) throw new ArgumentOutOfRangeException(nameof(Density), "Density must be larger than 0.");

        this.MeltingPoint = MeltingPoint;
        this.BoilingPoint = BoilingPoint;
        this.Density = Density;
        this.StateAtSTP = StateAtSTP;
    }
}