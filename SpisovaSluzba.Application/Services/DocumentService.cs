
using SpisovaSluzba.Application.Models;
using SpisovaSluzba.Application.Repositories;
using SpisovaSluzba.Contract.Requests;

namespace SpisovaSluzba.Application.Services
{
    /// <summary>
    /// Service for maintaining Documents.
    /// </summary>
    /// <param name="documentRepository">Document repository.</param>
    /// <param name="formatRepository">Format repository.</param>
    public class DocumentService(IDocumentRepository documentRepository, IFormatRepository formatRepository) : IDocumentService
    {
        private const string Some = "some";
        private const string Optional = "optional";

        private readonly IDocumentRepository _documentRepository = documentRepository;
        private readonly IFormatRepository _formatRepository = formatRepository;

        /// <inheritdoc/>
        public async Task<Document> CreateDocumentAsync(CreateDocumentRequest request, CancellationToken token = default)
        {
            var format = await _formatRepository.GetByNameAsync(request.Format, token);
            format ??= await _formatRepository.CreateAsync(request.Format, token);

            string someValue = CheckDataField(Some, request.Data);
            string optionalValue = CheckDataField(Optional, request.Data);

            var document = new Document
            {
                Id = request.Id,
                Tags = request.Tags,
                Data = new Content
                {
                    Id = Guid.NewGuid(),
                    DocumentId = request.Id,
                    Some = someValue,
                    Optional = optionalValue
                },
                FormatId = format.Id,
                Format = format
            };

            await _documentRepository.CreateDocumentAsync(document, token);

            return document;
        }

        /// <inheritdoc/>
        public async Task<Document?> GetByIdAsync(string id, CancellationToken token = default)
        {
            return await _documentRepository.GetByIdAsync(id, token);
        }

        /// <inheritdoc/>
        public async Task<Document?> UpdateDocumentAsync(UpdateDocumentRequest request, string id, CancellationToken token = default)
        {
            var format = await _formatRepository.GetByNameAsync(request.Format, token);
            format ??= await _formatRepository.CreateAsync(request.Format, token);

            string someValue = CheckDataField(Some, request.Data);
            string optionalValue = CheckDataField(Optional, request.Data);

            var document = new Document
            {
                Id = id,
                Tags = request.Tags,
                Data = new Content
                {
                    Id = Guid.NewGuid(),
                    DocumentId = id,
                    Some = someValue,
                    Optional = optionalValue
                },
                FormatId = format.Id,
                Format = format
            };

            bool result = await _documentRepository.UpdateDocumentAsync(document, token);

            return result ? document : null;
        }

        /// <summary>
        /// Method to find input field in input dictionary.
        /// </summary>
        /// <param name="fieldName">Key to the dictionary.</param>
        /// <param name="dict">Dictionary that should contain the required key.</param>
        /// <returns>Value of the required field.</returns>
        /// <exception cref="ArgumentException">Thrown when fieldName is not found.</exception>
        private static string CheckDataField(string fieldName, Dictionary<string, string> dict)
        {
            if (!dict.TryGetValue(fieldName, out string? value) || value is null)
            {
                throw new ArgumentException($"Field '{fieldName}' is required in Data.");
            }

            return value;
        }
    }
}