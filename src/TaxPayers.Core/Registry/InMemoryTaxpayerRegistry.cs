using System.Collections.Frozen;
using TaxPayers.Core.Common;
using TaxPayers.Core.Taxpayers;

namespace TaxPayers.Core.Registry;

/// <summary>
/// Keeps the taxpayer list in memory. A reload builds a new immutable snapshot and swaps it
/// atomically, so readers never see a partially loaded registry and no locks are needed.
/// </summary>
public sealed class InMemoryTaxpayerRegistry : ITaxpayerRegistry
{
    private Snapshot? _snapshot;

    public bool IsLoaded => Volatile.Read(ref _snapshot) is not null;

    public RegistryStatus Status
    {
        get
        {
            var snapshot = Volatile.Read(ref _snapshot);

            return new RegistryStatus(snapshot?.ById.Count ?? 0, snapshot?.LoadedAt);
        }
    }

    public void Replace(IEnumerable<Taxpayer> taxpayers, DateTimeOffset loadedAt)
    {
        ArgumentNullException.ThrowIfNull(taxpayers);

        // The source file can contain duplicated IDs; the last occurrence wins.
        var byId = new Dictionary<string, Taxpayer>(StringComparer.Ordinal);

        foreach (var taxpayer in taxpayers)
        {
            byId[taxpayer.Id] = taxpayer;
        }

        var byName = byId.Values
            .OrderBy(taxpayer => taxpayer.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(taxpayer => taxpayer.Id, StringComparer.Ordinal)
            .ToArray();

        Volatile.Write(ref _snapshot, new Snapshot(byId.ToFrozenDictionary(StringComparer.Ordinal), byName, loadedAt));
    }

    public Taxpayer? FindById(string id) =>
        Volatile.Read(ref _snapshot)?.ById.GetValueOrDefault(id);

    public PagedResult<Taxpayer> SearchByName(string name, int page, int pageSize)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        var snapshot = Volatile.Read(ref _snapshot);

        if (snapshot is null)
        {
            return new PagedResult<Taxpayer>([], page, pageSize, 0);
        }

        var term = name.Trim();
        var matches = snapshot.ByName
            .Where(taxpayer => Contains(taxpayer.Name, term) || Contains(taxpayer.CommercialName, term))
            .ToList();

        var items = matches
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<Taxpayer>(items, page, pageSize, matches.Count);
    }

    private static bool Contains(string? value, string term) =>
        value is not null && value.Contains(term, StringComparison.OrdinalIgnoreCase);

    private sealed record Snapshot(FrozenDictionary<string, Taxpayer> ById, Taxpayer[] ByName, DateTimeOffset LoadedAt);
}
