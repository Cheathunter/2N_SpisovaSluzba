
using Microsoft.EntityFrameworkCore;
using SpisovaSluzba.Application.Models;

namespace SpisovaSluzba.Application.Context
{
    /// <summary>
    /// EF database context class.
    /// </summary>
    /// <param name="options">Options use by DbContext.</param>
    public class SsDbContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Document> Documents => Set<Document>();
        public DbSet<Content> Contents => Set<Content>();
        public DbSet<Format> Formats => Set<Format>();

        /// <summary>
        /// Create 1:1 relation between Document and Content.
        /// Create 1:N relation between Format and Document.
        /// </summary>
        /// <param name="modelBuilder"><see cref="ModelBuilder"/></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Document>()
                .HasOne(static d => d.Data).WithOne(static c => c.Document).HasForeignKey<Content>(static c => c.DocumentId);

            modelBuilder.Entity<Format>()
                .HasMany(static f => f.Documents).WithOne(static d => d.Format).HasForeignKey(static d => d.FormatId);
        }
    }
}