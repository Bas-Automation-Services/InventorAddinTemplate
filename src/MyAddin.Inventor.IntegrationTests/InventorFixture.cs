using BasAutomation.Inventor.Core.Client;

namespace MyAddin.Inventor.IntegrationTests;

public class InventorFixture : IDisposable
{
    public InventorFixture()
    {
        InventorClient.Connect();
        Console.WriteLine($"Connected to Inventor {InventorClient.Application.SoftwareVersion.DisplayVersion}");
    }

    public void Dispose()
    {
        Console.WriteLine("Test fixture disposed - Inventor connection released");
    }
}
