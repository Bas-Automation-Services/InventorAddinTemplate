using BasAutomation.UI.Services;
using MyAddin.UI.ViewModels;
using Microsoft.Extensions.Logging;
using System.Windows;

namespace MyAddin.UI;

public partial class ShellWindow : Window
{
    public ShellWindow(ILogger<ShellWindow> logger, 
        ShellViewModel viewModel, 
        INavigationService navigationService)
    {
        InitializeComponent();
        DataContext = viewModel;

        navigationService.Initialize(GetNavigationFrame());
    }

    public System.Windows.Controls.Frame GetNavigationFrame() => shellFrame;
}