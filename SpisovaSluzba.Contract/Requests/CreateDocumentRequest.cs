
namespace SpisovaSluzba.Contract.Requests
{
    public class CreateDocumentRequest
    {
        public required string Id { get; init; }
        public required string[] Tags { get; init; }
        public required Dictionary<string, string> Data { get; init; }
        public required string Format { get; init; }
    }
}