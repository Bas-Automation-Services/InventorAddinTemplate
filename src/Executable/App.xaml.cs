using BasAutomation.UI.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;

namespace Executable;

public partial class App : Application
{
    // With designMode = true, you can run the UI without inventor
    // to test the WPF design with the mockup ('design') services 
    private const bool isDesignMode = true;

    public static IHost? AppHost { get; set; }
    public App()
    {
        AppHost = Host.CreateDefaultBuilder()
            .UseContentRoot(AppContext.BaseDirectory)
            .ConfigureServices((context, services) =>
            {
                // If inventor is referenced in the UI project, you must connect here to run out of process for testing.
                //if (!isDesignMode)
                //{
                //    InventorClient.Connect();
                //}

                MyAddin.UI.ServicesHelper.ConfigureServices(context, services, isDesignMode);
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await AppHost!.StartAsync();

        // show shell window and navigate to start page
        var window = AppHost.Services.GetRequiredService<MyAddin.UI.ShellWindow>();
        window.Show();

        var navigationService = AppHost.Services.GetRequiredService<INavigationService>();
        navigationService.NavigateTo(typeof(MyAddin.UI.ViewModels.StartViewModel).FullName);

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await AppHost!.StopAsync();

        base.OnExit(e);
    }
}