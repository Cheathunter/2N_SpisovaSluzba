
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SpisovaSluzba.Application.Models
{
    [Table("formats")]
    public record Format
    {
        [Key]
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public ICollection<Document> Documents { get; set; } = [];
    }
}