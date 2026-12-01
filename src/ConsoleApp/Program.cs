using BasAutomation.Inventor.Core.Client;
using MyAddin.Inventor.Documents;

namespace ConsoleApp;

/// <summary>
/// Attaches to a running Inventor and runs add-in code against it, so you can try code
/// without restarting Inventor. Open a part or assembly first, then run this project.
/// </summary>
internal class Program
{
    static void Main(string[] args)
    {
        InventorClient.Connect();

        var summary = new ActiveDocumentReader().Read();

        Console.WriteLine(summary?.ToString() ?? "No document is open in Inventor.");
    }
}
