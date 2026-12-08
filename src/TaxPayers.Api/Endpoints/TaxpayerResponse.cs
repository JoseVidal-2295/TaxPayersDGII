using TaxPayers.Core.Taxpayers;

namespace TaxPayers.Api.Endpoints;

/// <summary>Taxpayer information as published by the DGII.</summary>
/// <param name="Id">RNC (9 digits) or cédula (11 digits).</param>
/// <param name="IdType">Whether the identifier is an RNC or a cédula.</param>
/// <param name="Name">Legal name.</param>
/// <param name="CommercialName">Trade name, when registered.</param>
/// <param name="EconomicActivity">Main economic activity.</param>
/// <param name="StartDate">Date the taxpayer started operations.</param>
/// <param name="Status">Registry status, for example ACTIVO or SUSPENDIDO.</param>
/// <param name="PaymentRegime">Payment regime, for example NORMAL.</param>
public sealed record TaxpayerResponse(
    string Id,
    string IdType,
    string Name,
    string? CommercialName,
    string? EconomicActivity,
    DateOnly? StartDate,
    string Status,
    string? PaymentRegime)
{
    public static TaxpayerResponse From(Taxpayer taxpayer) => new(
        taxpayer.Id,
        taxpayer.IdType.ToString(),
        taxpayer.Name,
        taxpayer.CommercialName,
        taxpayer.EconomicActivity,
        taxpayer.StartDate,
        taxpayer.Status,
        taxpayer.PaymentRegime);
}
