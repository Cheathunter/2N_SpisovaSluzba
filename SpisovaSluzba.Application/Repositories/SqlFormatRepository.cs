
using Microsoft.EntityFrameworkCore;
using SpisovaSluzba.Application.Context;
using SpisovaSluzba.Application.Models;

namespace SpisovaSluzba.Application.Repositories
{
    /// <summary>
    /// Entity framework repository for Formats.
    /// </summary>
    /// <param name="context">Database context.</param>
    public class SqlFormatRepository(SsDbContext context) : IFormatRepository
    {
        private readonly SsDbContext _context = context;

        /// <inheritdoc/>
        public async Task<Format> CreateAsync(string name, CancellationToken token)
        {
            var exists = await _context.Formats.AnyAsync(f => f.Name == name, token);
            if (exists)
            {
                throw new DuplicateRecordException($"Attempt to save duplicated format '{name}'");
            }

            Format newFormat = new() { Id = Guid.NewGuid(), Name = name };

            await _context.Formats.AddAsync(newFormat, token);
            await _context.SaveChangesAsync(token);

            return newFormat;
        }

        /// <inheritdoc/>
        public async Task<Format?> GetByNameAsync(string name, CancellationToken token)
        {
            var format = await _context.Formats
                .Where(x => x.Name == name)
                .SingleOrDefaultAsync(token);

            return format;
        }
    }
}