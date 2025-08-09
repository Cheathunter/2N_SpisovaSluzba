using Microsoft.AspNetCore.OutputCaching;
using SpisovaSluzba.Api.Mapping;
using SpisovaSluzba.Application.Services;
using SpisovaSluzba.Contract.Requests;
using SpisovaSluzba.Contract.Responses;

namespace SpisovaSluzba.Api.Endpoints.Documents
{
    /// <summary>
    /// Update Document endpoint.
    /// </summary>
    public static class UpdateDocumentEndpoint
    {
        public const string Name = "UpdateDocument";

        /// <summary>
        /// Method to map Update Document endpoint.
        /// Refreshes the cache on update of Document.
        /// </summary>
        /// <param name="app">Endpoint router builder.</param>
        /// <returns>Json from <see cref="DocumentResponse"/> and Ok status or error status.</returns>
        public static IEndpointRouteBuilder MapUpdateDocument(this IEndpointRouteBuilder app)
        {
            app.MapPut(ApiEndpoints.Documents.Update, async (
                string id, UpdateDocumentRequest request, IOutputCacheStore outputCacheStore, 
                IDocumentService documentService, HttpContext context, CancellationToken token) =>
            {
                var document = await documentService.UpdateDocumentAsync(request, id, token);

                if (document == null)
                {
                    return Results.NotFound();
                }
                await outputCacheStore.EvictByTagAsync("documents", token);

                return TypedResults.Ok(document.MapToResponse());
            })
            .WithName(Name)
            .Produces<DocumentResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

            return app;
        }
    }
}