
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpisovaSluzba.Application.Models
{
    [Table("contents")]
    public record Content
    {
        [Key]
        public required Guid Id { get; set; }
        public required string Some { get; set; }
        public required string Optional { get; set; }
        public required string DocumentId { get; set; }
        public Document Document { get; set; } = null!;
    }
}