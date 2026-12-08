using TaxPayers.Core.Common;
using TaxPayers.Core.Taxpayers;

namespace TaxPayers.Core.Registry;

public interface ITaxpayerRegistry
{
    /// <summary>
    /// Gets a value indicating whether the registry has been loaded at least once.
    /// </summary>
    bool IsLoaded { get; }

    RegistryStatus Status { get; }

    Taxpayer? FindById(string id);

    PagedResult<Taxpayer> SearchByName(string name, int page, int pageSize);
}

public sealed record RegistryStatus(int TaxpayerCount, DateTimeOffset? LastLoadedAt);
