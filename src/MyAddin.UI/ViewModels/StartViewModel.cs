using BasAutomation.UI;
using BasAutomation.UI.Contracts;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MyAddin.Core.Documents;
using MyAddin.UI.Messages;
using Microsoft.Extensions.Logging;

namespace MyAddin.UI.ViewModels;

/// <summary>
/// Shows the active document. Reads it through <see cref="IActiveDocumentReader"/>, so the
/// page works the same in Inventor and in the Executable project (with a design-time reader).
/// </summary>
public partial class StartViewModel : ViewModelBase, INavigationAware
{
    private readonly ILogger<StartViewModel> logger;
    private readonly IActiveDocumentReader documentReader;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasDocument), nameof(Mass))]
    private DocumentSummary? document;

    public bool HasDocument => Document is not null;

    public string Mass => Document?.MassKg is { } kg ? $"{kg:0.###} kg" : "-";

    public StartViewModel(ILogger<StartViewModel> logger, IActiveDocumentReader documentReader)
    {
        this.logger = logger;
        this.documentReader = documentReader;
    }

    public void OnNavigatedTo(object parameter) => Refresh();

    public void OnNavigatedFrom()
    {
    }

    [RelayCommand]
    private void Refresh()
    {
        Document = documentReader.Read();
        logger.LogInformation("Read document: {Document}", Document?.FileName ?? "none");

        WeakReferenceMessenger.Default.Send(new StatusTextUpdatedMessage(
            Document is null ? "No document is open." : $"Read {Document.FileName}"));
    }
}
