using MendChem.Core.ElectronicStructure;

namespace MendChem.Core.Elements;

public sealed class ElementResult
{
    public ChemicalElement Element { get; }
    public IReadOnlyList<FillingStep> Steps { get; } 

    public ElementResult(ChemicalElement Element, IReadOnlyList<FillingStep> Steps)
    {
        if (Element is null) throw new ArgumentNullException(nameof(Element));
        if (Steps is null) throw new ArgumentNullException(nameof(Steps));

        this.Element = Element;
        this.Steps = Steps.ToArray();
    }
}