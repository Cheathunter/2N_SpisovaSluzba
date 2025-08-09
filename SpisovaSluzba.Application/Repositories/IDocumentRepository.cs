
using SpisovaSluzba.Application.Models;

namespace SpisovaSluzba.Application.Repositories
{
    /// <summary>
    /// Document repository
    /// </summary>
    public interface IDocumentRepository
    {
        /// <summary>
        /// Creates a <see cref="Document"/> in the current storage.
        /// </summary>
        /// <param name="document">Object to store.</param>
        /// <param name="token">Cancellation token.</param>
        /// <exception cref="DuplicateRecordException">In case of duplicate creation.</exception>
        /// <returns>True if record is created.</returns>
        Task<bool> CreateDocumentAsync(Document document, CancellationToken token = default);

        /// <summary>
        /// Updates the <see cref="Document"/> record in the current storage.
        /// </summary>
        /// <param name="document">Object to update.</param>
        /// <param name="token">Cancellation token.</param>
        /// <returns>True if record is updated.</returns>
        Task<bool> UpdateDocumentAsync(Document document, CancellationToken token = default);

        /// <summary>
        /// Finds and returns <see cref="Document"/> object with the selected Id.
        /// </summary>
        /// <param name="id">Id of the Document.</param>
        /// <param name="token">Cancellation token.</param>
        /// <returns>Document with the selected id. Null if it does not exist.</returns>
        Task<Document?> GetByIdAsync(string id, CancellationToken token = default);
    }
}