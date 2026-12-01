using BasAutomation.UI.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyAddin.Core.Documents;
using MyAddin.UI.Design;
using MyAddin.UI.ViewModels;
using MyAddin.UI.Views;

namespace MyAddin.UI;

public class ServicesHelper
{
    public static IServiceCollection ConfigureServices(HostBuilderContext context, 
        IServiceCollection services, bool isDesignMode = false)
    {
        // Default services
        services.AddScoped<INavigationService, NavigationService>();
        services.AddScoped<IDialogService, DialogService>();

        // Application services. In Inventor, MyAddin.Inventor registers the real ones
        // (AddInventorServices); design mode fills in stand-ins so the UI runs without Inventor.
        if (isDesignMode)
        {
            services.AddSingleton<IActiveDocumentReader, DesignActiveDocumentReader>();
        }

        // Pages and view models
        services.AddTransient<StartPage>();
        services.AddTransient<StartViewModel>();
        services.AddTransient<ShellWindow>();
        services.AddTransient<ShellViewModel>();

        // Configure pages 
        services.AddScoped<IPageService>(sp =>
        {
            var pageService = new PageService(sp);
            pageService.Configure<StartViewModel, StartPage>();
            return pageService;
        });

        return services;
    }
}