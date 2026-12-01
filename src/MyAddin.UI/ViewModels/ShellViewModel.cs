using BasAutomation.UI.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MyAddin.UI.Messages;
using Microsoft.Extensions.Logging;
using System.Reflection;
using BasAutomation.UI;

namespace MyAddin.UI.ViewModels;

public partial class ShellViewModel : ViewModelBase
{
    private readonly ILogger<ShellViewModel> logger;
    private readonly INavigationService navigationService;

    /// <summary>
    /// How long the status message will show 
    /// </summary>
    private const int messageDelay = 3000; 

    [ObservableProperty] private string statusText;

    private CancellationTokenSource? cancellationTokenSource;

    // clear the status message after 3 seconds of not receiving any changes
    partial void OnStatusTextChanged(string value)
    {
        cancellationTokenSource?.Cancel();
        cancellationTokenSource = new CancellationTokenSource();

        if (!string.IsNullOrEmpty(value))
        {
            var token = cancellationTokenSource.Token;

            Task.Run((Func<Task>)(async () =>
            {
                try
                {
                    await Task.Delay(messageDelay, token);

                    if (!token.IsCancellationRequested)
                    {
                        StatusText = string.Empty;
                    }
                }
                catch (TaskCanceledException)
                {
                    // ignore
                }
            }));
        }
    }
    
    public string Version => Assembly.GetExecutingAssembly().GetName().Version!.ToString();

    public ShellViewModel(ILogger<ShellViewModel> logger, INavigationService navigationService)
    {
        this.logger = logger;
        this.navigationService = navigationService;

        logger.LogInformation("Created ShellViewModel");

        WeakReferenceMessenger.Default.Register<StatusTextUpdatedMessage>(this, (recipient, message) => StatusText = message.Value);
    }

    [RelayCommand]
    private void OnLoaded()
    {
        navigationService.Navigated += OnNavigated;
    }

    [RelayCommand]
    private void OnUnloaded()
    {
        navigationService.Navigated -= OnNavigated;
    }
    
    private void OnNavigated(object sender, string viewModelName)
    {
    }

    private bool CanExecuteGoBack() => navigationService.CanGoBack;

    [RelayCommand(CanExecute = nameof(CanExecuteGoBack))]
    private void GoBack() => navigationService.GoBack();

    [RelayCommand()]
    private void GoHome() => navigationService.NavigateTo(typeof(StartViewModel).FullName);

    public void NavigateToPage(string pageKey)
    {
        navigationService.NavigateTo(pageKey);
    }
}