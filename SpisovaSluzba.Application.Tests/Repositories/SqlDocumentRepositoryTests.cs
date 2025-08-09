
using Microsoft.EntityFrameworkCore;
using SpisovaSluzba.Application.Context;
using SpisovaSluzba.Application.Models;
using SpisovaSluzba.Application.Repositories;

namespace SpisovaSluzba.Application.Tests.Repositories
{
    public class SqlDocumentRepositoryTests
    {
        private static readonly Guid Id = Guid.NewGuid();
        private readonly Document _document = new()
        {
            Id = "Id",
            Tags = ["First", "Second"],
            Data = new()
            {
                Id = Guid.NewGuid(),
                Some = "some",
                Optional = "opt",
                DocumentId = "Id"
            },
            FormatId = Id,
            Format = new()
            {
                Id = Id,
                Name = "xml"
            }
        };

        private readonly SsDbContext _context;
        private readonly SqlDocumentRepository _repository;

        public SqlDocumentRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<SsDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            _context = new(options);
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();

            _repository = new(_context);
        }

        [Fact]
        public async Task CreateDocumentAsync_ShouldReturnTrueOnCreate_WhenNotExists()
        {
            var created = await _repository.CreateDocumentAsync(_document, CancellationToken.None);

            Assert.True(created);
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

        [Fact(Skip = "Run the test manually")]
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