
using Microsoft.EntityFrameworkCore;
using SpisovaSluzba.Application.Context;
using SpisovaSluzba.Application.Repositories;

namespace SpisovaSluzba.Application.Tests.Repositories
{
    public class SqlFormatRepositoryTests
    {
        private readonly SsDbContext _context;
        private readonly SqlFormatRepository _repository;

        public SqlFormatRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<SsDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            _context = new SsDbContext(options);
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();

            _repository = new(_context);
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateFormat_WhenNotExists()
        {
            string formatName = "xml";

            var created = await _repository.CreateAsync(formatName, CancellationToken.None);

            Assert.Equal(formatName, created.Name);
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
            string formatName = "xml";

            var created = await _repository.CreateAsync(formatName, CancellationToken.None);
            var fetched = await _repository.GetByNameAsync(formatName, CancellationToken.None);

            Assert.Equal(formatName, created.Name);
            Assert.NotNull(fetched);
            Assert.Equal(created, fetched);
        }

        [Fact]
        public async Task GetByNameAsync_ShouldReturnNull_WhenNotExists()
        {
            var format = await _repository.GetByNameAsync("Nonexistent", CancellationToken.None);

            Assert.Null(format);
        }
    }
}