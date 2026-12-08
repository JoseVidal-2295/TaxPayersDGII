using System.Text;
using TaxPayers.Core.Registry;
using TaxPayers.Core.Taxpayers;

namespace TaxPayers.Tests;

public class DgiiRegistryParserTests
{
    [Fact]
    public async Task Parses_valid_lines_and_skips_malformed_ones()
    {
        using var reader = new StreamReader(TestFiles.SampleRegistry, Encoding.Latin1);

        var result = await DgiiRegistryParser.ParseAsync(reader);

        Assert.Equal(4, result.Taxpayers.Count);
        Assert.Equal(2, result.SkippedLines);
    }

    [Fact]
    public void Maps_every_column()
    {
        const string line = "101000015|ACME COMERCIAL SRL|ACME|VENTA AL POR MAYOR| | | | |14/02/1997|ACTIVO|NORMAL";

        Assert.True(DgiiRegistryParser.TryParseLine(line, out var taxpayer));
        Assert.NotNull(taxpayer);
        Assert.Equal("101000015", taxpayer.Id);
        Assert.Equal(TaxpayerIdType.Rnc, taxpayer.IdType);
        Assert.Equal("ACME COMERCIAL SRL", taxpayer.Name);
        Assert.Equal("ACME", taxpayer.CommercialName);
        Assert.Equal("VENTA AL POR MAYOR", taxpayer.EconomicActivity);
        Assert.Equal(new DateOnly(1997, 2, 14), taxpayer.StartDate);
        Assert.Equal("ACTIVO", taxpayer.Status);
        Assert.Equal("NORMAL", taxpayer.PaymentRegime);
    }

    [Fact]
    public void Blank_optional_columns_become_null()
    {
        const string line = "00100000017|JUAN PEREZ| | | | | | | |ACTIVO| ";

        Assert.True(DgiiRegistryParser.TryParseLine(line, out var taxpayer));
        Assert.NotNull(taxpayer);
        Assert.Null(taxpayer.CommercialName);
        Assert.Null(taxpayer.StartDate);
        Assert.Null(taxpayer.PaymentRegime);
        Assert.Equal(TaxpayerIdType.Cedula, taxpayer.IdType);
    }

    [Fact]
    public async Task Reads_accented_characters_from_latin1_files()
    {
        using var reader = new StreamReader(TestFiles.SampleRegistry, Encoding.Latin1);

        var result = await DgiiRegistryParser.ParseAsync(reader);

        Assert.Contains(result.Taxpayers, taxpayer => taxpayer.Name == "ASOCIACIÓN DE PEQUEÑOS PRODUCTORES");
    }
}
