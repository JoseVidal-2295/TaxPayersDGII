using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using TaxPayers.Core.Taxpayers;

namespace TaxPayers.Core.Registry;

/// <summary>
/// Parses the pipe-delimited taxpayer list published by the DGII (DGII_RNC.TXT).
/// </summary>
/// <remarks>
/// Expected columns: RNC/cédula | name | commercial name | economic activity | (4 unused) |
/// start date (dd/MM/yyyy) | status | payment regime. Lines that do not follow the layout
/// are counted and skipped instead of failing the whole import.
/// </remarks>
public static class DgiiRegistryParser
{
    private const char Separator = '|';
    private const int MinimumColumns = 11;

    private const int IdColumn = 0;
    private const int NameColumn = 1;
    private const int CommercialNameColumn = 2;
    private const int EconomicActivityColumn = 3;
    private const int StartDateColumn = 8;
    private const int StatusColumn = 9;
    private const int PaymentRegimeColumn = 10;

    public static async Task<RegistryParseResult> ParseAsync(TextReader reader, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reader);

        var taxpayers = new List<Taxpayer>();
        var skipped = 0;

        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (TryParseLine(line, out var taxpayer))
            {
                taxpayers.Add(taxpayer);
            }
            else
            {
                skipped++;
            }
        }

        return new RegistryParseResult(taxpayers, skipped);
    }

    internal static bool TryParseLine(string line, [NotNullWhen(true)] out Taxpayer? taxpayer)
    {
        taxpayer = null;
        var columns = line.Split(Separator);

        if (columns.Length < MinimumColumns)
        {
            return false;
        }

        var id = columns[IdColumn].Trim();
        var name = columns[NameColumn].Trim();

        if (id.Length is not (TaxpayerIdentifier.RncLength or TaxpayerIdentifier.CedulaLength)
            || !id.All(char.IsAsciiDigit)
            || name.Length == 0)
        {
            return false;
        }

        taxpayer = new Taxpayer(
            Id: id,
            Name: name,
            CommercialName: NullIfEmpty(columns[CommercialNameColumn]),
            EconomicActivity: NullIfEmpty(columns[EconomicActivityColumn]),
            StartDate: ParseDate(columns[StartDateColumn]),
            Status: columns[StatusColumn].Trim(),
            PaymentRegime: NullIfEmpty(columns[PaymentRegimeColumn]));

        return true;
    }

    private static string? NullIfEmpty(string value)
    {
        var trimmed = value.Trim();

        return trimmed.Length == 0 ? null : trimmed;
    }

    private static DateOnly? ParseDate(string value) =>
        DateOnly.TryParseExact(value.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;
}

public sealed record RegistryParseResult(IReadOnlyList<Taxpayer> Taxpayers, int SkippedLines);
