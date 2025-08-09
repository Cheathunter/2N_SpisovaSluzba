
namespace SpisovaSluzba.Contract.Requests
{
    public class UpdateDocumentRequest
    {
        public required string[] Tags { get; init; }
        public required Dictionary<string, string> Data { get; init; }
        public required string Format { get; init; }
    }
}