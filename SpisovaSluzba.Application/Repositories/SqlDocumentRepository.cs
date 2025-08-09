
using Microsoft.EntityFrameworkCore;
using SpisovaSluzba.Application.Context;
using SpisovaSluzba.Application.Models;

namespace SpisovaSluzba.Application.Repositories
{
    /// <summary>
    /// Entity framework repository for Documents.
    /// </summary>
    /// <param name="context">Database context.</param>
    public class SqlDocumentRepository(SsDbContext context) : IDocumentRepository
    {
        private readonly SsDbContext _context = context;

        /// <inheritdoc/>
        public async Task<bool> CreateDocumentAsync(Document document, CancellationToken token = default)
        {
            var exists = await _context.Documents.AnyAsync(d => d.Id == document.Id, token);
            if (exists)
            {
                throw new DuplicateRecordException($"Attempt to save duplicated document '{document.Id}'");
            }

            await _context.Contents.AddAsync(document.Data, token);
            await _context.Documents.AddAsync(document, token);
            await _context.SaveChangesAsync(token);

            return true;
        }

        /// <inheritdoc/>
        public async Task<Document?> GetByIdAsync(string id, CancellationToken token = default)
        {
            var document = await _context.Documents
                .Where(x => x.Id == id)
                .Select(d => new Document
                    {
                        Id = d.Id,
                        Tags = d.Tags,
                        Data = d.Data,
                        FormatId = d.FormatId,
                        Format = d.Format
                    })
                .SingleOrDefaultAsync(token);

            return document;
        }

        /// <inheritdoc/>
        public async Task<bool> UpdateDocumentAsync(Document document, CancellationToken token = default)
        {
            bool exists = await _context.Documents.AnyAsync(x => x.Id == document.Id, token);
            if (!exists)
            {
                return false;
            }

            // Delete the content linked to the document
            await _context.Contents.Where(x => x.DocumentId == document.Id).ExecuteDeleteAsync(token);

            // Add the updated content to the document
            await _context.Contents.AddAsync(document.Data, token);

            // Update all the properties of the current document
            await _context.Documents
                .Where(x => x.Id == document.Id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.Tags, document.Tags), token);
            await _context.SaveChangesAsync(token);

            return true;
        }
    }
}