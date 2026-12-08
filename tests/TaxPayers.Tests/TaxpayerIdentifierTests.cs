using TaxPayers.Core.Taxpayers;

namespace TaxPayers.Tests;

public class TaxpayerIdentifierTests
{
    [Theory]
    [InlineData("101000015", "101000015")]
    [InlineData("1-01-00001-5", "101000015")]
    [InlineData("001-0000001-7", "00100000017")]
    [InlineData("402 1234567 8", "40212345678")]
    public void Valid_identifiers_are_normalized(string input, string expected)
    {
        Assert.True(TaxpayerIdentifier.TryNormalize(input, out var id));
        Assert.Equal(expected, id);
    }

    [Theory]
    [InlineData("101000016")]      // wrong RNC check digit
    [InlineData("00100000018")]    // wrong cédula check digit
    [InlineData("12345")]
    [InlineData("10100001A")]
    [InlineData("")]
    [InlineData(null)]
    public void Invalid_identifiers_are_rejected(string? input)
    {
        Assert.False(TaxpayerIdentifier.TryNormalize(input, out _));
    }
}
