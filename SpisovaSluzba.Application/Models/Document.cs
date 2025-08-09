
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpisovaSluzba.Application.Models
{
    [Table("documents")]
    public record Document
    {
        [Key]
        public required string Id { get; set; }
        public required string[] Tags { get; set; }
        public required Content Data { get; set; }
        public required Guid FormatId { get; set; }
        public Format Format { get; set; } = null!;
    }
}