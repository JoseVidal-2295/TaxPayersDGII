using TaxPayers.Core.Registry;

namespace TaxPayers.Api.Endpoints;

/// <summary>
/// Returns 503 while the taxpayer list is still being loaded at startup,
/// so clients can tell "not loaded yet" apart from "not found".
/// </summary>
internal sealed class RegistryAvailableFilter : IEndpointFilter
{
    private readonly ITaxpayerRegistry _registry;

    public RegistryAvailableFilter(ITaxpayerRegistry registry)
    {
        _registry = registry;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        if (!_registry.IsLoaded)
        {
            return TypedResults.Problem(
                title: "Registry not available",
                detail: "The taxpayer registry is still loading. Try again in a few moments.",
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        return await next(context);
    }
}
