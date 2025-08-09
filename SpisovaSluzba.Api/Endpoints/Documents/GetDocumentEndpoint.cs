using SpisovaSluzba.Api.Mapping;
using SpisovaSluzba.Application.Services;
using SpisovaSluzba.Contract.Responses;

namespace SpisovaSluzba.Api.Endpoints.Documents
{
    /// <summary>
    /// Get Document endpoint.
    /// </summary>
    public static class GetDocumentEndpoint
    {
        public const string Name = "GetDocument";

        /// <summary>
        /// Method to map Get Document endpoint.
        /// Uses cache to eliminate identical requests.
        /// </summary>
        /// <param name="app">Endpoint router builder.</param>
        /// <returns>Json from <see cref="DocumentResponse"/> and Ok status or error status.</returns>
        public static IEndpointRouteBuilder MapGetDocument(this IEndpointRouteBuilder app)
        {
            app.MapGet(ApiEndpoints.Documents.Get, async (
                string id, IDocumentService documentService, HttpContext context, CancellationToken token) =>
            {
                var document = await documentService.GetByIdAsync(id, token);

                if (document is null)
                {
                    return Results.NotFound();
                }

                var response = document.MapToResponse();

                return TypedResults.Ok(response);
            })
            .WithName(Name)
            .Produces<DocumentResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .CacheOutput("DocumentsCache");

            return app;
        }
    }
}
