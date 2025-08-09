
using SpisovaSluzba.Application.Repositories;

namespace SpisovaSluzba.Application.Tests.Repositories
{
    public class InMemoryFormatRepositoryTests
    {
        private readonly InMemoryFormatRepository _repository;

        public InMemoryFormatRepositoryTests()
        {
            _repository = new InMemoryFormatRepository();
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateFormat_WhenNotExists()
        {
            var formatName = "xml";

            var format = await _repository.CreateAsync(formatName, CancellationToken.None);

            Assert.Equal(formatName, format.Name);
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_WhenFormatAlreadyExists()
        {
            var formatName = "xml";
            await _repository.CreateAsync(formatName, CancellationToken.None);

            await Assert.ThrowsAsync<DuplicateRecordException>(() => _repository.CreateAsync(formatName, CancellationToken.None));
        }

        [Fact]
        public async Task GetByNameAsync_ShouldReturnFormat_WhenExists()
        {
            var formatName = "xml";
            await _repository.CreateAsync(formatName, CancellationToken.None);

            var format = await _repository.GetByNameAsync(formatName, CancellationToken.None);

            Assert.NotNull(format);
            Assert.Equal(formatName, format.Name);
        }

        [Fact]
        public async Task GetByNameAsync_ShouldReturnNull_WhenNotExists()
        {
            var formatName = "NON_EXISTENT";

            var format = await _repository.GetByNameAsync(formatName, CancellationToken.None);

            Assert.Null(format);
        }
    }
}
