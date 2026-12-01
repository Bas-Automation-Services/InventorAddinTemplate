using MyAddin.Core.Documents;

namespace MyAddin.UI.Design;

/// <summary>
/// Stands in for Inventor when the UI runs on its own (the Executable project, design mode).
/// </summary>
public class DesignActiveDocumentReader : IActiveDocumentReader
{
    public DocumentSummary? Read() =>
        new("Bracket.ipt", DocumentKind.Part, "BR-1001", "Mounting bracket", 0.42);
}
