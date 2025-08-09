
using Microsoft.AspNetCore.OutputCaching;
using SpisovaSluzba.Api.Mapping;
using SpisovaSluzba.Application;
using SpisovaSluzba.Application.Services;
using SpisovaSluzba.Contract.Requests;
using SpisovaSluzba.Contract.Responses;

namespace SpisovaSluzba.Api.Endpoints.Documents
{
    /// <summary>
    /// Create Document endpoint.
    /// </summary>
    public static class CreateDocumentEndpoint
    {
        public const string Name = "CreateDocument";

        /// <summary>
        /// Method to map Create Document endpoint.
        /// Refreshes the cache on creation of Document.
        /// </summary>
        /// <param name="app">Endpoint router builder.</param>
        /// <returns>Json from <see cref="DocumentResponse"/> and Created status or error status.</returns>
        public static IEndpointRouteBuilder MapCreateDocument(this IEndpointRouteBuilder app)
        {
            app.MapPost(ApiEndpoints.Documents.Create, async (
                CreateDocumentRequest request, IOutputCacheStore outputCacheStore,
                IDocumentService documentService, CancellationToken token) =>
            {
                try
                {
                    var document = await documentService.CreateDocumentAsync(request, token);
                    await outputCacheStore.EvictByTagAsync("documents", token);
                    var response = document.MapToResponse();
                    return TypedResults.CreatedAtRoute(response, GetDocumentEndpoint.Name, new { id = document.Id });
                }
                catch (DuplicateRecordException ex)
                {
                    return Results.Conflict(new { Error = ex.Message });
                }
            })
            .WithName(Name)
            .Produces<DocumentResponse>(StatusCodes.Status201Created)
            .Produces<DocumentResponse>(StatusCodes.Status409Conflict);

            return app;
        }
    }
}
