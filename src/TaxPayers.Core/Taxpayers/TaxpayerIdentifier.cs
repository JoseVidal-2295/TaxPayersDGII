namespace TaxPayers.Core.Taxpayers;

/// <summary>
/// Validates RNC and cédula numbers, including their check digits.
/// </summary>
public static class TaxpayerIdentifier
{
    public const int RncLength = 9;
    public const int CedulaLength = 11;

    private static readonly int[] RncWeights = [7, 9, 8, 6, 5, 4, 3, 2];

    /// <summary>
    /// Removes formatting characters (spaces and hyphens) and validates the result.
    /// </summary>
    public static bool TryNormalize(string? input, out string id)
    {
        id = string.Concat((input ?? string.Empty).Where(character => character is not ('-' or ' ')));

        return id.All(char.IsAsciiDigit) && id.Length switch
        {
            RncLength => HasValidRncCheckDigit(id),
            CedulaLength => HasValidCedulaCheckDigit(id),
            _ => false,
        };
    }

    private static bool HasValidRncCheckDigit(string rnc)
    {
        var sum = 0;

        for (var i = 0; i < RncWeights.Length; i++)
        {
            sum += (rnc[i] - '0') * RncWeights[i];
        }

        var expected = (11 - (sum % 11)) switch
        {
            10 => 1,
            11 => 2,
            var digit => digit,
        };

        return rnc[^1] - '0' == expected;
    }

    // Luhn algorithm applied to the first ten digits.
    private static bool HasValidCedulaCheckDigit(string cedula)
    {
        var sum = 0;

        for (var i = 0; i < CedulaLength - 1; i++)
        {
            var product = (cedula[i] - '0') * (i % 2 == 0 ? 1 : 2);
            sum += product > 9 ? product - 9 : product;
        }

        var expected = (10 - (sum % 10)) % 10;

        return cedula[^1] - '0' == expected;
    }
}
