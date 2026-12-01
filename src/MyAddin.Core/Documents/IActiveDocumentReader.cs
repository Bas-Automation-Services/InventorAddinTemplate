namespace MyAddin.Core.Documents;

/// <summary>
/// Reads the document the user is working on. Implemented in MyAddin.Inventor; the rest
/// of the add-in only depends on this interface.
/// </summary>
public interface IActiveDocumentReader
{
    /// <summary>The active document, or null when no document is open.</summary>
    DocumentSummary? Read();
}
