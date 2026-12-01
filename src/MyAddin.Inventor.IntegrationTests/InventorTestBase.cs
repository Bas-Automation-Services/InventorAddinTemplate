using BasAutomation.Inventor.Core.Client;
using Inventor;
using Xunit.Abstractions;
using Application = Inventor.Application;

namespace MyAddin.Inventor.IntegrationTests;

public abstract class InventorTestBase : IDisposable
{
    protected readonly Application _app;
    protected readonly ITestOutputHelper _output;

    // The documents the user had open before the test: cleanup leaves these alone.
    private readonly HashSet<string> _openBeforeTest;

    protected InventorTestBase(InventorFixture fixture, ITestOutputHelper output)
    {
        _app = InventorClient.Application;
        _output = output;
        _openBeforeTest = _app.Documents.Cast<Document>().Select(d => d.FullDocumentName).ToHashSet();

        TestDataPath = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "TestData",
            GetType().Name);

        Directory.CreateDirectory(TestDataPath);
    }

    public string TestDataPath { get; }

    /// <summary>
    /// Closes the documents the test opened, without saving. Documents that were open before
    /// the test (the user's work) stay open.
    /// </summary>
    protected void CleanupTestDocuments()
    {
        var opened = _app.Documents.Cast<Document>()
            .Where(d => !_openBeforeTest.Contains(d.FullDocumentName))
            .ToList();

        foreach (var doc in opened)
        {
            try
            {
                doc.Close(true);
            }
            catch (Exception ex)
            {
                _output?.WriteLine($"Cleanup warning: {ex.Message}");
            }
        }
    }

    public virtual void Dispose()
    {
        CleanupTestDocuments();

        if (Directory.Exists(TestDataPath))
        {
            Directory.Delete(TestDataPath, true);
        }
    }
}
