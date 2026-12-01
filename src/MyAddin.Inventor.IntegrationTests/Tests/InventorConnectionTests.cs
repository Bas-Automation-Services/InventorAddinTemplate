using Xunit.Abstractions;

namespace MyAddin.Inventor.IntegrationTests.Tests;

[Collection(TestConstants.CollectionName)]
public class InventorConnectionTests(InventorFixture fixture, ITestOutputHelper output)
    : InventorTestBase(fixture, output)
{
    [Fact]
    public void CanConnectToInventor()
    {
        Assert.NotNull(_app);
        _output.WriteLine($"Connected to Inventor {_app.SoftwareVersion.DisplayVersion}");
    }
}
