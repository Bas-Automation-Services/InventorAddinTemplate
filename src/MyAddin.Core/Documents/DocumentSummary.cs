namespace MyAddin.Core.Documents;

public enum DocumentKind
{
    Part,
    Assembly,
    Drawing,
    Presentation,
    Other
}

/// <summary>
/// What the add-in knows about an Inventor document, without any Inventor types.
/// Logic on this record can be unit-tested without Inventor running.
/// </summary>
/// <param name="MassKg">Null for documents without mass (drawings, presentations).</param>
public record DocumentSummary(string FileName, DocumentKind Kind, string PartNumber, string Description, double? MassKg)
{
    /// <summary>"Part number - description", falling back to the file name when both are empty.</summary>
    public string Title => (PartNumber.Trim(), Description.Trim()) switch
    {
        ("", "") => FileName,
        (var number, "") => number,
        ("", var description) => description,
        var (number, description) => $"{number} - {description}"
    };

    public override string ToString()
    {
        var mass = MassKg is { } kg ? $"{kg:0.###} kg" : "-";
        return $"{Title}\n\nFile: {FileName}\nType: {Kind}\nMass: {mass}";
    }
}
