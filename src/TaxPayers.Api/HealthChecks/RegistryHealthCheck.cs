using Microsoft.Extensions.Diagnostics.HealthChecks;
using TaxPayers.Core.Registry;

namespace TaxPayers.Api.HealthChecks;

internal sealed class RegistryHealthCheck : IHealthCheck
{
    private readonly ITaxpayerRegistry _registry;

    public RegistryHealthCheck(ITaxpayerRegistry registry)
    {
        _registry = registry;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var status = _registry.Status;
        var data = new Dictionary<string, object>
        {
            ["taxpayers"] = status.TaxpayerCount,
            ["lastLoadedAt"] = status.LastLoadedAt?.ToString("O") ?? "never",
        };

        var result = _registry.IsLoaded
            ? HealthCheckResult.Healthy("Taxpayer registry loaded.", data)
            : HealthCheckResult.Degraded("Taxpayer registry has not been loaded yet.", data: data);

        return Task.FromResult(result);
    }
}
