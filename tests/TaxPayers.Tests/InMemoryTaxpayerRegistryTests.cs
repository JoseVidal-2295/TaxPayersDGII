using TaxPayers.Core.Registry;
using TaxPayers.Core.Taxpayers;

namespace TaxPayers.Tests;

public class InMemoryTaxpayerRegistryTests
{
    private static readonly DateTimeOffset LoadedAt = new(2026, 1, 15, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Is_not_loaded_until_the_first_replace()
    {
        var registry = new InMemoryTaxpayerRegistry();

        Assert.False(registry.IsLoaded);
        Assert.Null(registry.FindById("101000015"));
    }

    [Fact]
    public void Finds_taxpayers_by_id()
    {
        var registry = CreateRegistry();

        Assert.Equal("ACME COMERCIAL SRL", registry.FindById("101000015")?.Name);
        Assert.Equal(LoadedAt, registry.Status.LastLoadedAt);
    }

    [Fact]
    public void Searches_legal_and_commercial_names_ignoring_case()
    {
        var registry = CreateRegistry();

        var byLegalName = registry.SearchByName("constructora", page: 1, pageSize: 10);
        var byCommercialName = registry.SearchByName("acme", page: 1, pageSize: 10);

        Assert.Equal("130123454", Assert.Single(byLegalName.Items).Id);
        Assert.Equal("101000015", Assert.Single(byCommercialName.Items).Id);
    }

    [Fact]
    public void Paginates_results_sorted_by_name()
    {
        var registry = new InMemoryTaxpayerRegistry();
        registry.Replace(
            [Taxpayer("101000015", "C COMPANY"), Taxpayer("130123454", "A COMPANY"), Taxpayer("401122332", "B COMPANY")],
            LoadedAt);

        var page = registry.SearchByName("company", page: 2, pageSize: 2);

        Assert.Equal(3, page.TotalCount);
        Assert.Equal(2, page.TotalPages);
        Assert.Equal("C COMPANY", Assert.Single(page.Items).Name);
    }

    [Fact]
    public void Duplicate_ids_keep_the_last_occurrence()
    {
        var registry = new InMemoryTaxpayerRegistry();
        registry.Replace([Taxpayer("101000015", "OLD NAME"), Taxpayer("101000015", "NEW NAME")], LoadedAt);

        Assert.Equal(1, registry.Status.TaxpayerCount);
        Assert.Equal("NEW NAME", registry.FindById("101000015")?.Name);
    }

    private static InMemoryTaxpayerRegistry CreateRegistry()
    {
        var registry = new InMemoryTaxpayerRegistry();
        registry.Replace(
            [
                new Taxpayer("101000015", "ACME COMERCIAL SRL", "ACME", null, null, "ACTIVO", "NORMAL"),
                new Taxpayer("130123454", "CONSTRUCTORA DEL CARIBE SA", "CARIBE BUILD", null, null, "ACTIVO", "NORMAL"),
            ],
            LoadedAt);

        return registry;
    }

    private static Taxpayer Taxpayer(string id, string name) => new(id, name, null, null, null, "ACTIVO", null);
}
