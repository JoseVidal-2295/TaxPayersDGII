namespace TaxPayers.Core.Taxpayers;

/// <summary>
/// A taxpayer registered with the Dominican Republic tax authority (DGII).
/// </summary>
public sealed record Taxpayer(
    string Id,
    string Name,
    string? CommercialName,
    string? EconomicActivity,
    DateOnly? StartDate,
    string Status,
    string? PaymentRegime)
{
    public TaxpayerIdType IdType => Id.Length == TaxpayerIdentifier.CedulaLength ? TaxpayerIdType.Cedula : TaxpayerIdType.Rnc;
}
