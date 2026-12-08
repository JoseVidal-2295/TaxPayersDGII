using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace TaxPayers.Core.Registry;

/// <summary>
/// Loads the registry when the application starts and refreshes it periodically.
/// A failed refresh keeps serving the previously loaded data.
/// </summary>
internal sealed class RegistryRefreshService : BackgroundService
{
    private readonly TaxpayerRegistryLoader _loader;
    private readonly DgiiRegistryOptions _options;
    private readonly ILogger<RegistryRefreshService> _logger;

    public RegistryRefreshService(
        TaxpayerRegistryLoader loader,
        IOptions<DgiiRegistryOptions> options,
        ILogger<RegistryRefreshService> logger)
    {
        _loader = loader;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_options.RefreshInterval);

        do
        {
            try
            {
                await _loader.LoadAsync(stoppingToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                _logger.LogError(exception, "Taxpayer registry refresh failed");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
