namespace MendChem.Core.ElectronicStructure;

public sealed class BuildResult
{
    public ElectronConfiguration Configuration { get; }
    public IReadOnlyList<FillingStep> Steps { get; }

    public BuildResult(ElectronConfiguration Configuration, IReadOnlyList<FillingStep> Steps)
    {
        if (Configuration is null) throw new ArgumentNullException(nameof(Configuration));
        if (Steps is null) throw new ArgumentNullException(nameof(Steps));

        this.Configuration = Configuration;
        this.Steps = Steps.ToArray();
    }
}