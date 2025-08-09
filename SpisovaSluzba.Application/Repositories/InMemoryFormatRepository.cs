
using SpisovaSluzba.Application.Models;

namespace SpisovaSluzba.Application.Repositories
{
    /// <summary>
    /// In-memory repository for Format.
    /// </summary>
    public class InMemoryFormatRepository : IFormatRepository
    {
        private readonly Dictionary<string, Format> _formats = [];

        /// <inheritdoc/>
        public Task<Format> CreateAsync(string name, CancellationToken token)
        {
            Format newFormat = new() { Id = Guid.NewGuid(), Name = name };
            bool result = _formats.TryAdd(name, newFormat);

            if (!result)
            {
                throw new DuplicateRecordException($"Attempt to save duplicated format '{name}'");
            }

            return Task.FromResult(newFormat)!;
        }

        /// <inheritdoc/>
        public Task<Format?> GetByNameAsync(string name, CancellationToken token)
        {
            return Task.FromResult(_formats.GetValueOrDefault(name));
        }
    }
}