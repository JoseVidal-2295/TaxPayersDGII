namespace TaxPayers.Api.Endpoints;

/// <summary>Minimal RFC 7807 problem description.</summary>
public sealed record ProblemDetailsResponse(string Title, string Detail);
