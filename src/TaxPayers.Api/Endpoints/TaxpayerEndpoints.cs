using Microsoft.AspNetCore.Http.HttpResults;
using TaxPayers.Core.Common;
using TaxPayers.Core.Registry;
using TaxPayers.Core.Taxpayers;

namespace TaxPayers.Api.Endpoints;

public static class TaxpayerEndpoints
{
    public const int MinimumSearchLength = 3;
    public const int MaximumPageSize = 100;

    public static IEndpointRouteBuilder MapTaxpayerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/taxpayers")
            .WithTags("Taxpayers")
            .AddEndpointFilter<RegistryAvailableFilter>();

        group.MapGet("/{id}", GetById)
            .WithName("GetTaxpayerById")
            .WithSummary("Gets a taxpayer by RNC or cédula.")
            .WithDescription("Hyphens and spaces are ignored. The check digit is validated before searching.");

        group.MapGet("/", Search)
            .WithName("SearchTaxpayers")
            .WithSummary("Searches taxpayers by legal or commercial name.");

        return app;
    }

    internal static Results<Ok<TaxpayerResponse>, NotFound<ProblemDetailsResponse>, ValidationProblem> GetById(
        string id,
        ITaxpayerRegistry registry)
    {
        if (!TaxpayerIdentifier.TryNormalize(id, out var normalizedId))
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(id)] = ["Enter a valid RNC (9 digits) or cédula (11 digits)."],
            });
        }

        var taxpayer = registry.FindById(normalizedId);

        return taxpayer is null
            ? TypedResults.NotFound(new ProblemDetailsResponse("Taxpayer not found", $"No taxpayer is registered with ID {normalizedId}."))
            : TypedResults.Ok(TaxpayerResponse.From(taxpayer));
    }

    internal static Results<Ok<PagedResult<TaxpayerResponse>>, ValidationProblem> Search(
        string name,
        ITaxpayerRegistry registry,
        int page = 1,
        int pageSize = 20)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < MinimumSearchLength)
        {
            errors[nameof(name)] = [$"Enter at least {MinimumSearchLength} characters."];
        }

        if (page < 1)
        {
            errors[nameof(page)] = ["Page must be 1 or greater."];
        }

        if (pageSize is < 1 or > MaximumPageSize)
        {
            errors[nameof(pageSize)] = [$"Page size must be between 1 and {MaximumPageSize}."];
        }

        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        var result = registry.SearchByName(name, page, pageSize);
        var response = new PagedResult<TaxpayerResponse>(
            result.Items.Select(TaxpayerResponse.From).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);

        return TypedResults.Ok(response);
    }
}
