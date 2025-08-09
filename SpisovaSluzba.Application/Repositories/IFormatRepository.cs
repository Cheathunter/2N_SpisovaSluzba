
using SpisovaSluzba.Application.Models;

namespace SpisovaSluzba.Application.Repositories
{
    /// <summary>
    /// Format repository.
    /// </summary>
    public interface IFormatRepository
    {
        /// <summary>
        /// Returns a <see cref="Format"/> object with the selected name.
        /// </summary>
        /// <param name="name">Name of the Format.</param>
        /// <param name="token">Cancellation token.</param>
        /// <returns>Format with the selected name. Null if it does not exist.</returns>
        Task<Format?> GetByNameAsync(string name, CancellationToken token = default);

        /// <summary>
        /// Creates a <see cref="Format"/> object in the current storage.
        /// </summary>
        /// <param name="name">Name of the Format.</param>
        /// <param name="token">Cancellation token.</param>
        /// <returns>Created Format object.</returns>
        Task<Format> CreateAsync(string name, CancellationToken token = default);
    }
}