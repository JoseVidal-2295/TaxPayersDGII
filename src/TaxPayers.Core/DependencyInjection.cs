using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaxPayers.Core.Registry;

namespace TaxPayers.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddTaxpayerRegistry(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DgiiRegistryOptions>()
            .Bind(configuration.GetSection(DgiiRegistryOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<InMemoryTaxpayerRegistry>();
        services.AddSingleton<ITaxpayerRegistry>(provider => provider.GetRequiredService<InMemoryTaxpayerRegistry>());

        // The registry file is large, so allow more time than the default 100 seconds.
        services.AddHttpClient(TaxpayerRegistryLoader.HttpClientName, client => client.Timeout = TimeSpan.FromMinutes(5));
        services.AddSingleton<TaxpayerRegistryLoader>();
        services.AddHostedService<RegistryRefreshService>();

        return services;
    }
}
