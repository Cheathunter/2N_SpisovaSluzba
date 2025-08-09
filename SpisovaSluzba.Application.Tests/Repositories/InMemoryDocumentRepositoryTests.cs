
using SpisovaSluzba.Application.Models;
using SpisovaSluzba.Application.Repositories;

namespace SpisovaSluzba.Application.Tests.Repositories
{
    public class InMemoryDocumentRepositoryTests
    {
        private readonly Document _document = new()
        {
            Id = "Id",
            Tags = ["First", "Second"],
            Data = new ()
            {
                Id = Guid.NewGuid(),
                Some = "some",
                Optional = "opt",
                DocumentId = "Id"
            },
            FormatId = Guid.NewGuid()
        };

        private readonly InMemoryDocumentRepository _repository;

        public InMemoryDocumentRepositoryTests()
        {
            _repository = new InMemoryDocumentRepository();
        }

        [Fact]
        public async Task CreateDocumentAsync_ShouldReturnTrueOnCreate_WhenNotExists()
        {
            var result = await _repository.CreateDocumentAsync(_document, CancellationToken.None);

            Assert.True(result);
        }

        [Fact]
        public async Task CreateDocumentAsync_ShouldThrow_WhenDocumentAlreadyExists()
        {
            await _repository.CreateDocumentAsync(_document, CancellationToken.None);

            await Assert.ThrowsAsync<DuplicateRecordException>(() => _repository.CreateDocumentAsync(_document, CancellationToken.None));
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnDocument_WhenExists()
        {
            await _repository.CreateDocumentAsync(_document, CancellationToken.None);

            var document = await _repository.GetByIdAsync(_document.Id, CancellationToken.None);

            Assert.NotNull(document);
            Assert.Equal(_document.Id, document.Id);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
        {
            const string id = "NON_EXISTENT";

            var document = await _repository.GetByIdAsync(id, CancellationToken.None);

            Assert.Null(document);
        }

        [Fact]
        public async Task UpdateDocumentAsync_ShouldReturnTrue_WhenExists()
        {
            await _repository.CreateDocumentAsync(_document, CancellationToken.None);

            bool result = await _repository.UpdateDocumentAsync(_document, CancellationToken.None);

            Assert.True(result);
        }

        [Fact]
        public async Task UpdateDocumentAsync_ShouldReturnFalse_WhenNotExists()
        {
            bool result = await _repository.UpdateDocumentAsync(_document, CancellationToken.None);

            Assert.False(result);
        }
    }
}