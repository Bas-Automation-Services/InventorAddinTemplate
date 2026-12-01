using MyAddin.Core.Documents;

namespace MyAddin.Core.Tests;

public class DocumentSummaryTests
{
    [Theory]
    [InlineData("P-100", "Bracket", "P-100 - Bracket")]
    [InlineData("P-100", "", "P-100")]
    [InlineData("", "Bracket", "Bracket")]
    [InlineData(" ", " ", "Bracket.ipt")]
    public void Title_CombinesPartNumberAndDescription(string partNumber, string description, string expected)
    {
        var summary = new DocumentSummary("Bracket.ipt", DocumentKind.Part, partNumber, description, 1.5);

        Assert.Equal(expected, summary.Title);
    }

    [Fact]
    public void ToString_ShowsDashWithoutMass()
    {
        var summary = new DocumentSummary("Sheet.idw", DocumentKind.Drawing, "", "", null);

        Assert.Contains("Mass: -", summary.ToString());
    }
}
