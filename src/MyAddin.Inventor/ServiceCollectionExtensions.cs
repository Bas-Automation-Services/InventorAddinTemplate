using Microsoft.Extensions.DependencyInjection;
using MyAddin.Core.Documents;
using MyAddin.Inventor.Documents;

namespace MyAddin.Inventor;

public static class ServiceCollectionExtensions
{
    /// <summary>Registers the services that talk to Inventor.</summary>
    public static IServiceCollection AddInventorServices(this IServiceCollection services)
    {
        services.AddSingleton<IActiveDocumentReader, ActiveDocumentReader>();
        return services;
    }
}
