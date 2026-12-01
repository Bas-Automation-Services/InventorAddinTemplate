using BasAutomation.Inventor.Core.Client;
using BasAutomation.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using MyAddin.Core;
using MyAddin.Inventor;
using MyAddin.UI;

namespace MyAddin.Implementation;

/// <summary>
/// The real add-in plugin. Loaded into a private <see cref="System.Runtime.Loader.AssemblyLoadContext"/>
/// by <c>MyAddin.Addin.Plugin</c> (the COM-registered shim). This type deliberately has no
/// <c>[ComVisible]</c>/<c>[Guid]</c> attributes — COM activation goes through the shim; this
/// type is only ever instantiated via reflection from <c>RibbonPluginShim</c>.
/// </summary>
public class Plugin : RibbonPluginBase
{
    /// <summary>
    /// The unique add-in ID. This must match the Guid on the COM-registered shim
    /// (see <c>MyAddin.Addin.Plugin</c>).
    /// </summary>
    public override string AddInClientId => "A35BF192-8E9E-4596-AEA6-54F645056AE6";

    /// <summary>
    /// Specifies the configuration type for this plugin.
    /// </summary>
    protected override Type GetAppConfigType() => typeof(AppConfig);

    /// <summary>
    /// Load all CommandDefinition's from the Inventor assembly.
    /// Adding these to the ribbon is handled by the base class. 
    /// </summary>
    protected override void LoadCommandDefinitions()
    {
        var assembly = typeof(Plugin).Assembly;

        var factory = new CommandDefinitionFactory(assembly);
        var definitions = factory.GetCommandDefinitions().ToList();

        CommandDefinitions.AddRange(definitions);
    }

    /// <summary>
    /// Configure core and UI services for the add-in.
    /// </summary>
    /// <param name="context"></param>
    /// <param name="services"></param>
    public override void ConfigureServices(HostBuilderContext context, IServiceCollection services)
    {
        // Configuration
        var configSection = context.Configuration.GetSection(nameof(AppConfig));
        services.Configure<AppConfig>(configSection);
        var appConfig = configSection.Get<AppConfig>();

        // Load AppSettings from AppData folder
        var settingsPath = Path.Combine(LoggingHelpers.GetAppDataFolder(appConfig.AppDataFolder), "settings.json");

        // Ensure directory exists
        var settingsDirectory = Path.GetDirectoryName(settingsPath);
        if (!Directory.Exists(settingsDirectory))
        {
            Directory.CreateDirectory(settingsDirectory);
        }

        // Load or create settings
        AppSettings appSettings;
        if (File.Exists(settingsPath))
        {
            // Load existing settings
            var settingsConfig = new ConfigurationBuilder()
                .AddJsonFile(settingsPath, optional: false, reloadOnChange: true)
                .Build();

            appSettings = new AppSettings();
            settingsConfig.Bind(appSettings);
        }
        else
        {
            // Create default settings
            appSettings = new AppSettings();

            // Save defaults to file
            var json = JsonSerializer.Serialize(appSettings, new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });

            File.WriteAllText(settingsPath, json);
        }

        // Register the settings object in the dependency injection container
        services.AddSingleton(appSettings);

        // Logging
        LoggingHelpers.AddLoggingInSubDirectory(services, appConfig.AppDataFolder);

        // Inventor services (MyAddin.Inventor)
        services.AddInventorServices();

        // Ui services
        ServicesHelper.ConfigureServices(context, services);
   }
}