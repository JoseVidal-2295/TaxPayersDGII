using System.IO.Compression;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace TaxPayers.Core.Registry;

/// <summary>
/// Reads the DGII taxpayer list from a local file or downloads it, and loads it into the registry.
/// </summary>
public sealed class TaxpayerRegistryLoader
{
    public const string HttpClientName = "DgiiRegistry";

    // The DGII publishes the file in Latin-1 (ISO-8859-1).
    private static readonly Encoding SourceEncoding = Encoding.Latin1;

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly InMemoryTaxpayerRegistry _registry;
    private readonly DgiiRegistryOptions _options;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<TaxpayerRegistryLoader> _logger;

    public TaxpayerRegistryLoader(
        IHttpClientFactory httpClientFactory,
        InMemoryTaxpayerRegistry registry,
        IOptions<DgiiRegistryOptions> options,
        TimeProvider timeProvider,
        ILogger<TaxpayerRegistryLoader> logger)
    {
        _httpClientFactory = httpClientFactory;
        _registry = registry;
        _options = options.Value;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        RegistryParseResult result;

        if (!string.IsNullOrWhiteSpace(_options.FilePath) && File.Exists(_options.FilePath))
        {
            _logger.LogInformation("Loading taxpayer registry from {FilePath}", _options.FilePath);

            using var reader = new StreamReader(_options.FilePath, SourceEncoding);
            result = await DgiiRegistryParser.ParseAsync(reader, cancellationToken);
        }
        else if (_options.DownloadUrl is not null)
        {
            _logger.LogInformation("Downloading taxpayer registry from {DownloadUrl}", _options.DownloadUrl);
            result = await DownloadAsync(_options.DownloadUrl, cancellationToken);
        }
        else
        {
            throw new InvalidOperationException(
                $"Configure either '{DgiiRegistryOptions.SectionName}:FilePath' or '{DgiiRegistryOptions.SectionName}:DownloadUrl'.");
        }

        _registry.Replace(result.Taxpayers, _timeProvider.GetUtcNow());

        _logger.LogInformation(
            "Taxpayer registry loaded with {Count} taxpayers ({Skipped} lines skipped)",
            _registry.Status.TaxpayerCount,
            result.SkippedLines);
    }

    private async Task<RegistryParseResult> DownloadAsync(Uri downloadUrl, CancellationToken cancellationToken)
    {
        // The archive is buffered to a temporary file because ZipArchive needs a seekable stream.
        var tempFile = Path.GetTempFileName();

        try
        {
            var httpClient = _httpClientFactory.CreateClient(HttpClientName);

            await using (var download = await httpClient.GetStreamAsync(downloadUrl, cancellationToken))
            await using (var file = File.Create(tempFile))
            {
                await download.CopyToAsync(file, cancellationToken);
            }

            using var archive = ZipFile.OpenRead(tempFile);
            var entry = archive.Entries.FirstOrDefault(item => item.Name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidDataException("The downloaded archive does not contain a .txt file.");

            using var reader = new StreamReader(entry.Open(), SourceEncoding);

            return await DgiiRegistryParser.ParseAsync(reader, cancellationToken);
        }
        finally
        {
            File.Delete(tempFile);
        }
    }
}
