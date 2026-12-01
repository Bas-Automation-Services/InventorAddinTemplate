using Inventor;
using Xunit.Abstractions;

namespace MyAddin.Inventor.IntegrationTests.Tests;

[Collection(TestConstants.CollectionName)]
public class DocumentTests(InventorFixture fixture, ITestOutputHelper output)
    : InventorTestBase(fixture, output)
{
    [Fact]
    public void CanCreatePartDocument()
    {
        // Arrange
        var originalCount = _app.Documents.Count;

        // Act
        var partDoc = _app.Documents.Add(DocumentTypeEnum.kPartDocumentObject) as PartDocument;

        // Assert
        Assert.NotNull(partDoc);
        Assert.Equal(originalCount + 1, _app.Documents.Count);

        _output.WriteLine($"Created part: {partDoc.DisplayName}");

        // Cleanup
        partDoc.Close(true);
    }

    [Fact]
    public void CanCreateAssemblyDocument()
    {
        // Arrange
        var originalCount = _app.Documents.Count;

        // Act
        var assemblyDoc = _app.Documents.Add(DocumentTypeEnum.kAssemblyDocumentObject) as AssemblyDocument;

        // Assert
        Assert.NotNull(assemblyDoc);
        Assert.Equal(originalCount + 1, _app.Documents.Count);

        _output.WriteLine($"Created assembly: {assemblyDoc.DisplayName}");

        // Cleanup
        assemblyDoc.Close(true);
    }
}
