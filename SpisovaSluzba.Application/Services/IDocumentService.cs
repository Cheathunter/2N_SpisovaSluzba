using SpisovaSluzba.Application.Models;
using SpisovaSluzba.Contract.Requests;

namespace SpisovaSluzba.Application.Services
{
    /// <summary>
    /// Document service.
    /// </summary>
    public interface IDocumentService
    {
        /// <summary>
        /// Service for creating <see cref="Document"/> in the selected storage.
        /// </summary>
        /// <param name="request">Object of document creation request - <see cref="CreateDocumentRequest"/>.</param>
        /// <param name="token">Cancellation token.</param>
        /// <returns>Returns created <see cref="Document"/> object.</returns>
        Task<Document> CreateDocumentAsync(CreateDocumentRequest request, CancellationToken token = default);

        /// <summary>
        /// Updates stored Document with the identical Id.
        /// </summary>
        /// <param name="request">Object of document update request - <see cref="UpdateDocumentRequest"/>.</param>
        /// <param name="id">Id of the updated Document.</param>
        /// <param name="token">Cancellation token.</param>
        /// <returns>Updated object of <see cref="Document"/>. Null if not found.</returns>
        Task<Document?> UpdateDocumentAsync(UpdateDocumentRequest request, string id, CancellationToken token = default);

        /// <summary>
        /// Gathers <see cref="Document"/> object with the identical Id.
        /// </summary>
        /// <param name="id">Id of the Document.</param>
        /// <param name="token">Cancellation token.</param>
        /// <returns>Found Document. Null when not found.</returns>
        Task<Document?> GetByIdAsync(string id, CancellationToken token = default);
    }
}