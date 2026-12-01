using BasAutomation.Inventor.Core.Extensions;
using BasAutomation.Inventor.Core.Properties;
using Inventor;
using MyAddin.Core.Documents;
using MyAddin.Inventor.Documents;
using Xunit.Abstractions;

namespace MyAddin.Inventor.IntegrationTests.Tests;

[Collection(TestConstants.CollectionName)]
public class ActiveDocumentReaderTests(InventorFixture fixture, ITestOutputHelper output)
    : InventorTestBase(fixture, output)
{
    [Fact]
    public void Read_ReturnsPropertiesOfActivePart()
    {
        var part = (PartDocument)_app.Documents.Add(DocumentTypeEnum.kPartDocumentObject);
        try
        {
            ((Document)part).SetProperty(InventorPropertyName.PartNumber, "P-100");
            ((Document)part).SetProperty(InventorPropertyName.Description, "Bracket");

            var summary = new ActiveDocumentReader().Read();

            Assert.NotNull(summary);
            Assert.Equal(DocumentKind.Part, summary.Kind);
            Assert.Equal("P-100 - Bracket", summary.Title);
            Assert.Equal(0, summary.MassKg);
            _output.WriteLine(summary.ToString());
        }
        finally
        {
            part.Close(true);
        }
    }
}
