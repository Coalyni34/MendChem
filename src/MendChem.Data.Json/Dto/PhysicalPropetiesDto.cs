using MendChem.Core.Common;

namespace MendChem.Data.Json.Dto;

public sealed class PhysicalPropertiesDto
{
    public decimal? MeltingPoint { get; set; }
    public decimal? BoilingPoint { get; set; }
    public decimal? Density { get; set; }
    public StateAtSTP StateAtSTP { get; set; }
}