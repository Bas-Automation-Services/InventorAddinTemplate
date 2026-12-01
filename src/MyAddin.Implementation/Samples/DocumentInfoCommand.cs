using BasAutomation.Inventor.Core.Client;
using MyAddin.Core.Documents;
using System.Drawing;
using System.Windows;

namespace MyAddin.Implementation.Samples;

/// <summary>
/// Puts the Document info button on the Sample tab in parts, assemblies and drawings.
/// Every CommandDefinition in this assembly is picked up by Plugin.LoadCommandDefinitions.
/// </summary>
public class DocumentInfoCommandDefinition : CommandDefinition
{
    public DocumentInfoCommandDefinition()
    {
        RibbonLocations.Add(new RibbonLocation(RibbonEnvironment.Part, CommonRibbonElements.SampleTab, CommonRibbonElements.SamplePanel));
        RibbonLocations.Add(new RibbonLocation(RibbonEnvironment.Assembly, CommonRibbonElements.SampleTab, CommonRibbonElements.SamplePanel));
        RibbonLocations.Add(new RibbonLocation(RibbonEnvironment.Drawing, CommonRibbonElements.SampleTab, CommonRibbonElements.SamplePanel));

        Command = new DocumentInfoCommand();
    }

    public override IInventorButtonCommand Command { get; }
    public override bool ShowText => true;
    public override bool UseLargeIcon => true;
}

/// <summary>
/// Shows the part number, description and mass of the active document. The command only
/// knows <see cref="IActiveDocumentReader"/>; reading Inventor happens in MyAddin.Inventor.
/// </summary>
public class DocumentInfoCommand : ServiceAwareButtonCommandBase
{
    public override void Execute()
    {
        var summary = GetService<IActiveDocumentReader>().Read();

        MessageBox.Show(summary?.ToString() ?? "No document is open.", DisplayName);
    }

    public override bool CanExecute() => InventorClient.Application.ActiveDocument is not null;

    public override string DisplayName => "Document info";

    public override Icon Icon => Properties.Resources.DocumentInfo;
}
