
using SpisovaSluzba.Application.Models;

namespace SpisovaSluzba.Application.Repositories
{
    /// <summary>
    /// In-memory repository for Documents.
    /// </summary>
    public class InMemoryDocumentRepository : IDocumentRepository
    {
        private readonly Dictionary<string, Document> _documents = [];

        /// <inheritdoc/>
        public Task<bool> CreateDocumentAsync(Document document, CancellationToken token = default)
        {
            bool result = _documents.TryAdd(document.Id, document);

            if (!result)
            {
                throw new DuplicateRecordException($"Attempt to save duplicated doocument '{document.Id}'");
            }

            return Task.FromResult(true);
        }

        /// <inheritdoc/>
        public Task<Document?> GetByIdAsync(string id, CancellationToken token = default)
        {
            return Task.FromResult(_documents.GetValueOrDefault(id));
        }

        /// <inheritdoc/>
        public Task<bool> UpdateDocumentAsync(Document document, CancellationToken token = default)
        {
            bool exists = _documents.TryGetValue(document.Id, out _);

            if (!exists)
            {
                return Task.FromResult(false);
            }

            _documents[document.Id] = document;

            return Task.FromResult(true);
        }
    }
}