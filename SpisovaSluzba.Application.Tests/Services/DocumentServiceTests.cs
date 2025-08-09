
using Moq;
using SpisovaSluzba.Application.Models;
using SpisovaSluzba.Application.Repositories;
using SpisovaSluzba.Application.Services;
using SpisovaSluzba.Contract.Requests;

namespace SpisovaSluzba.Application.Tests.Services
{
    public class DocumentServiceTests
    {
        private readonly Mock<IDocumentRepository> _documentRepoMock = new();
        private readonly Mock<IFormatRepository> _formatRepoMock = new();
        private readonly DocumentService _service;

        public DocumentServiceTests()
        {
            _service = new DocumentService(_documentRepoMock.Object, _formatRepoMock.Object);
        }

        [Fact]
        public async Task CreateDocumentAsync_ShouldUseExistingFormat_WhenFound()
        {
            var format = new Format { Id = Guid.NewGuid(), Name = "xml" };
            _formatRepoMock
                .Setup(r => r.GetByNameAsync("xml", It.IsAny<CancellationToken>()))
                .ReturnsAsync(format);

            var request = new CreateDocumentRequest
            {
                Id = "Id",
                Tags = ["First", "Second"],
                Data = new()
                {
                    { "some", "some" },
                    { "optional", "opt" }
                },
                Format = "xml"
            };

            var result = await _service.CreateDocumentAsync(request);

            Assert.Equal(format.Id, result.FormatId);
            _formatRepoMock.Verify(static r => r.CreateAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CreateDocumentAsync_ShouldCreateFormat_WhenNotFound()
        {
            var createdFormat = new Format { Id = Guid.NewGuid(), Name = "xml" };
            _formatRepoMock
                .Setup(r => r.GetByNameAsync("xml", It.IsAny<CancellationToken>()))
                .ReturnsAsync((Format?)null);
            
            _formatRepoMock
                .Setup(r => r.CreateAsync("xml", It.IsAny<CancellationToken>()))
                .ReturnsAsync(createdFormat);

            var request = new CreateDocumentRequest
            {
                Id = "Id",
                Tags = ["First", "Second"],
                Data = new()
                {
                    { "some", "some" },
                    { "optional", "opt" }
                },
                Format = "xml"
            };

            var result = await _service.CreateDocumentAsync(request);

            Assert.Equal(createdFormat.Id, result.FormatId);
            _formatRepoMock.Verify(static r => r.CreateAsync("xml", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateDocumentAsync_ShouldThrow_WhenDataMissingSome()
        {
            var format = new Format { Id = Guid.NewGuid(), Name = "xml" };
            _formatRepoMock
                .Setup(r => r.GetByNameAsync("xml", It.IsAny<CancellationToken>()))
                .ReturnsAsync(format);

            var request = new CreateDocumentRequest
            {
                Id = "Id",
                Tags = ["First", "Second"],
                Data = new()
                {
                    { "optional", "opt" }
                },
                Format = "xml"
            };

            await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateDocumentAsync(request));
        }

        [Fact]
        public async Task CreateDocumentAsync_ShouldThrow_WhenDataMissingOptional()
        {
            var format = new Format { Id = Guid.NewGuid(), Name = "xml" };
            _formatRepoMock
                .Setup(r => r.GetByNameAsync("xml", It.IsAny<CancellationToken>()))
                .ReturnsAsync(format);

            var request = new CreateDocumentRequest
            {
                Id = "Id",
                Tags = ["First", "Second"],
                Data = new()
                {
                    { "some", "some" },
                },
                Format = "xml"
            };

            await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateDocumentAsync(request));
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnDocument()
        {
            Guid id = Guid.NewGuid();
            var doc = new Document {
                Id = "Id",
                Tags = ["First", "Second"],
                Data = new()
                {
                    Id = Guid.NewGuid(),
                    Some = "some",
                    Optional = "opt",
                    DocumentId = "Id"
                },
                FormatId = id,
                Format = new()
                {
                    Id = id,
                    Name = "xml"
                }
            };
            _documentRepoMock
                .Setup(r => r.GetByIdAsync("Id", It.IsAny<CancellationToken>()))
                .ReturnsAsync(doc);

            var result = await _service.GetByIdAsync("Id");

            Assert.Same(doc, result);
        }

        [Fact]
        public async Task UpdateDocumentAsync_ShouldReturnDocument_WhenUpdateSucceeds()
        {
            var format = new Format { Id = Guid.NewGuid(), Name = "xml" };
            _formatRepoMock
                .Setup(r => r.GetByNameAsync("xml", It.IsAny<CancellationToken>()))
                .ReturnsAsync(format);

            _documentRepoMock
                .Setup(r => r.UpdateDocumentAsync(It.IsAny<Document>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var request = new UpdateDocumentRequest
            {
                Format = "xml",
                Tags = ["First", "Second"],
                Data = new()
                {
                    { "some", "some" },
                    { "optional", "opt" }
                }
            };

            var result = await _service.UpdateDocumentAsync(request, "Id");

            Assert.NotNull(result);
            Assert.Equal("Id", result.Id);
            _documentRepoMock.Verify(r => r.UpdateDocumentAsync(It.Is<Document>(d => d.Id == "Id"), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateDocumentAsync_ShouldReturnNull_WhenUpdateFails()
        {
            var format = new Format { Id = Guid.NewGuid(), Name = "xml" };
            _formatRepoMock
                .Setup(r => r.GetByNameAsync("xml", It.IsAny<CancellationToken>()))
                .ReturnsAsync(format);

            _documentRepoMock
                .Setup(r => r.UpdateDocumentAsync(It.IsAny<Document>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var request = new UpdateDocumentRequest
            {
                Format = "xml",
                Tags = [],
                Data = new()
                {
                    { "some", "some" },
                    { "optional", "opt" }
                }
            };

            var result = await _service.UpdateDocumentAsync(request, "Id");

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateDocumentAsync_ShouldThrow_WhenDataMissingSome()
        {
            var format = new Format { Id = Guid.NewGuid(), Name = "xml" };
            _formatRepoMock
                .Setup(r => r.GetByNameAsync("xml", It.IsAny<CancellationToken>()))
                .ReturnsAsync(format);

            var request = new UpdateDocumentRequest
            {
                Format = "xml",
                Tags = [],
                Data = new()
                {
                    { "optional", "opt" }
                }
            };

            await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateDocumentAsync(request, ""));
        }

        [Fact]
        public async Task UpdateDocumentAsync_ShouldThrow_WhenDataMissingOptional()
        {
            var format = new Format { Id = Guid.NewGuid(), Name = "xml" };
            _formatRepoMock
                .Setup(r => r.GetByNameAsync("xml", It.IsAny<CancellationToken>()))
                .ReturnsAsync(format);

            var request = new UpdateDocumentRequest
            {
                Format = "xml",
                Tags = [],
                Data = new()
                {
                    { "some", "some" }
                }
            };

            await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateDocumentAsync(request, ""));
        }
    }
}
