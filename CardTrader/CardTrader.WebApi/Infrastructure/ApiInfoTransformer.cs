using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CardTrader.WebApi.Infrastructure;

/// <summary>
/// Adds the title and version to the OpenAPI document.
/// </summary>
internal sealed class ApiInfoTransformer : IOpenApiDocumentTransformer
{
    /// <inheritdoc />
    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Info = new OpenApiInfo
        {
            Title = "CardTrader API",
            Version = "v1"
        };

        return Task.CompletedTask;
    }
}
