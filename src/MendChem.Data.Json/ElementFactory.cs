using MendChem.Core.Elements;
using MendChem.Core.ElectronicStructure;
using MendChem.Data.Json.Dto;

namespace MendChem.Data.Json;

public sealed class ElementFactory
{
    private readonly ElectronConfigurationBuilder _builder;

    public ElementFactory(ElectronConfigurationBuilder builder)
    {
        if (builder is null) throw new ArgumentNullException(nameof(builder));
        _builder = builder;
    }

    public ElementResult Create(ElementDto dto)
    {
        if (dto is null)
            throw new ArgumentNullException(nameof(dto));

        if (dto.Isotopes is null)
            throw new ArgumentException("Isotopes cannot be null.", nameof(dto));

        if (dto.PhysicalProperties is null)
            throw new ArgumentException("PhysicalProperties cannot be null.", nameof(dto));

        if (dto.ChemicalProperties is null)
            throw new ArgumentException("ChemicalProperties cannot be null.", nameof(dto));

        var buildResult = _builder.Build(dto.Z);

        var isotopes = dto.Isotopes
            .Select(i => new Isotope(
                dto.Z,
                i.Neutrons,
                i.ExactMass,
                i.NaturalAbundance,
                i.IsStable))
            .ToArray();

        var physicalProperties = new PhysicalProperties(
            dto.PhysicalProperties.MeltingPoint,
            dto.PhysicalProperties.BoilingPoint,
            dto.PhysicalProperties.Density,
            dto.PhysicalProperties.StateAtSTP);

        var chemicalProperties = new ChemicalProperties(
            dto.ChemicalProperties.Electronegativity,
            dto.ChemicalProperties.OxidationStates,
            dto.ChemicalProperties.CovalentRadius,
            dto.ChemicalProperties.IonizationEnergies);

        var element = new ChemicalElement(
            dto.Z,
            dto.Symbol,
            dto.Name,
            dto.Category,
            buildResult.Configuration,
            isotopes,
            chemicalProperties,
            physicalProperties,
            dto.TabulatedMass);

        return new ElementResult(element, buildResult.Steps);
    }

    public IReadOnlyList<ElementResult> CreateAll(IEnumerable<ElementDto> dtos)
    {
        if (dtos is null)
            throw new ArgumentNullException(nameof(dtos));

        return dtos.Select(Create).ToArray();
    }
}