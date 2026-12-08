using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaxPayers.Api.Endpoints;
using TaxPayers.Core.Common;
using TaxPayers.Core.Registry;

namespace TaxPayers.Tests;

public class TaxpayerApiTests : IClassFixture<TaxpayerApiTests.ApiFactory>
{
    private readonly ApiFactory _factory;

    public TaxpayerApiTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_by_id_returns_the_taxpayer()
    {
        var client = await _factory.CreateLoadedClientAsync();

        var taxpayer = await client.GetFromJsonAsync<TaxpayerResponse>("/api/taxpayers/1-01-00001-5");

        Assert.NotNull(taxpayer);
        Assert.Equal("ACME COMERCIAL SRL", taxpayer.Name);
        Assert.Equal("Rnc", taxpayer.IdType);
    }

    [Fact]
    public async Task Get_by_id_returns_404_for_unknown_taxpayers()
    {
        var client = await _factory.CreateLoadedClientAsync();

        var response = await client.GetAsync("/api/taxpayers/40212345678");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_by_id_returns_400_for_invalid_identifiers()
    {
        var client = await _factory.CreateLoadedClientAsync();

        var response = await client.GetAsync("/api/taxpayers/101000016");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Search_returns_paged_results()
    {
        var client = await _factory.CreateLoadedClientAsync();

        var result = await client.GetFromJsonAsync<PagedResult<TaxpayerResponse>>("/api/taxpayers?name=caribe&page=1&pageSize=10");

        Assert.NotNull(result);
        Assert.Equal("130123454", Assert.Single(result.Items).Id);
    }

    [Theory]
    [InlineData("/api/taxpayers?name=ab")]
    [InlineData("/api/taxpayers?name=acme&pageSize=500")]
    public async Task Search_validates_the_query(string url)
    {
        var client = await _factory.CreateLoadedClientAsync();

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Health_endpoint_reports_the_registry_state()
    {
        var client = await _factory.CreateLoadedClientAsync();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    public sealed class ApiFactory : WebApplicationFactory<Program>
    {
        public async Task<HttpClient> CreateLoadedClientAsync()
        {
            var client = CreateClient();
            var registry = Services.GetRequiredService<ITaxpayerRegistry>();
            var timeout = DateTime.UtcNow.AddSeconds(10);

            // The registry is loaded by a background service when the host starts.
            while (!registry.IsLoaded && DateTime.UtcNow < timeout)
            {
                await Task.Delay(50);
            }

            Assert.True(registry.IsLoaded, "The registry was not loaded in time.");

            return client;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["DgiiRegistry:FilePath"] = TestFiles.SampleRegistry,
                    ["DgiiRegistry:DownloadUrl"] = null,
                }));
        }
    }
}
