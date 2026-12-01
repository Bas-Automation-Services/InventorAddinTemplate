using BasAutomation.Inventor.Core.Client;
using BasAutomation.Inventor.Core.Extensions;
using BasAutomation.Inventor.Core.Properties;
using Inventor;
using MyAddin.Core.Documents;

namespace MyAddin.Inventor.Documents;

/// <summary>
/// Reads the active document through the Inventor API and turns it into a
/// <see cref="DocumentSummary"/>, so no Inventor types leak into the rest of the add-in.
/// </summary>
public class ActiveDocumentReader : IActiveDocumentReader
{
    public DocumentSummary? Read()
    {
        if (InventorClient.Application.ActiveDocument is null) return null;

        // The edit document: when the user edits a part inside an assembly, this is the part.
        var doc = InventorClient.GetActiveEditDocument();
        var kind = ToKind(doc.DocumentType);

        return new DocumentSummary(
            FileName: System.IO.Path.GetFileName(doc.FullFileName),
            Kind: kind,
            PartNumber: doc.GetPropertyValue(InventorPropertyName.PartNumber)?.ToString() ?? "",
            Description: doc.GetPropertyValue(InventorPropertyName.Description)?.ToString() ?? "",
            MassKg: ReadMassKg(doc));
    }

    // Inventor's mass properties are in kg (database units). Drawings and presentations have none.
    private static double? ReadMassKg(Document doc) => doc switch
    {
        PartDocument part => Math.Round(part.ComponentDefinition.MassProperties.Mass, 3),
        AssemblyDocument assembly => Math.Round(assembly.ComponentDefinition.MassProperties.Mass, 3),
        _ => null
    };

    private static DocumentKind ToKind(DocumentTypeEnum type) => type switch
    {
        DocumentTypeEnum.kPartDocumentObject => DocumentKind.Part,
        DocumentTypeEnum.kAssemblyDocumentObject => DocumentKind.Assembly,
        DocumentTypeEnum.kDrawingDocumentObject => DocumentKind.Drawing,
        DocumentTypeEnum.kPresentationDocumentObject => DocumentKind.Presentation,
        _ => DocumentKind.Other
    };
}
