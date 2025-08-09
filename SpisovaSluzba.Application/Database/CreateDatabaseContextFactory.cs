using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using SpisovaSluzba.Application.Context;

namespace SpisovaSluzba.Application.Database
{
    /// <summary>
    /// Dummy database context factory only to create database from the actual EF migration.
    /// </summary>
    public class DummyContextFactory : IDesignTimeDbContextFactory<SsDbContext>
    {
        public SsDbContext CreateDbContext(string[] args)
        {
            var basePath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "SpisovaSluzba.Api"));

            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.Development.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DatabaseConnection");

            var optionsBuilder = new DbContextOptionsBuilder<SsDbContext>();
            optionsBuilder.UseNpgsql(connectionString);

            return new SsDbContext(optionsBuilder.Options);
        }
    }
}