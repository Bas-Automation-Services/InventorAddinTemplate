using System.Windows.Controls;
using MyAddin.UI.ViewModels;

namespace MyAddin.UI.Views;

public partial class StartPage : Page
{
    public StartPage(StartViewModel viewModel)
    {
        DataContext = viewModel;
        InitializeComponent();
    }
}