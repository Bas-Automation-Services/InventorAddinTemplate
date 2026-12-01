using System.Drawing;
using BasAutomation.Inventor.Core.Client;
using BasAutomation.UI.Services;
using Microsoft.Extensions.Logging;
using MyAddin.UI;
using MyAddin.UI.ViewModels;

namespace MyAddin.Implementation.Samples;

/// <summary>
/// Puts the Document window button on the Sample tab in parts, assemblies and drawings.
/// </summary>
public class SampleUiCommandDefinition : CommandDefinition
{
    public SampleUiCommandDefinition()
    {
        RibbonLocations.Add(new RibbonLocation(RibbonEnvironment.Part, CommonRibbonElements.SampleTab, CommonRibbonElements.SamplePanel));
        RibbonLocations.Add(new RibbonLocation(RibbonEnvironment.Assembly, CommonRibbonElements.SampleTab, CommonRibbonElements.SamplePanel));
        RibbonLocations.Add(new RibbonLocation(RibbonEnvironment.Drawing, CommonRibbonElements.SampleTab, CommonRibbonElements.SamplePanel));

        Command = new SampleUiCommand();
    }

    public override IInventorButtonCommand Command { get; }
    public override bool ShowText => true;
    public override bool UseLargeIcon => true;
}

/// <summary>
/// Opens the shell window (MyAddin.UI) on its start page, which shows the active document.
/// The window service creates the window and its services in their own scope.
/// </summary>
public class SampleUiCommand : ServiceAwareButtonCommandBase
{
    public override void Execute()
    {
        logger?.LogInformation("Opening the document window");

        GetService<IWindowService>().ShowWindow<ShellWindow>(window =>
        {
            window.Loaded += (_, _) =>
            {
                if (window.DataContext is ShellViewModel viewModel)
                {
                    viewModel.NavigateToPage(typeof(StartViewModel).FullName!);
                }
            };
        });
    }

    public override bool CanExecute() => InventorClient.Application.ActiveDocument is not null;

    public override string DisplayName => "Document window";

    public override Icon Icon => Properties.Resources.DocumentWindow;
}
