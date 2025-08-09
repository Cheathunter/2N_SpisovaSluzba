
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using SpisovaSluzba.Application.Context;
using SpisovaSluzba.Application.Database;
using SpisovaSluzba.Application.Repositories;
using SpisovaSluzba.Application.Services;

namespace SpisovaSluzba.Application
{
    public static class ServiceExtension
    {
        /// <summary>
        /// Registration of services used for DI.
        /// </summary>
        /// <param name="services">Current service collection.</param>
        /// <param name="dataStorage">Selected data storage.</param>
        /// <returns>Enhanced service collection.</returns>
        public static IServiceCollection AddApplication(this IServiceCollection services, string? dataStorage)
        {
            services.AddScoped<IDocumentRepository, SqlDocumentRepository>();
            if (dataStorage == null || dataStorage.Equals("InMemory", StringComparison.OrdinalIgnoreCase))
            {
                services.AddSingleton<IDocumentRepository, InMemoryDocumentRepository>();
                services.AddSingleton<IFormatRepository, InMemoryFormatRepository>();
            }
            else
            {
                services.AddScoped<IDocumentRepository, SqlDocumentRepository>();
                services.AddScoped<IFormatRepository, SqlFormatRepository>();
            }
            services.AddScoped<IDocumentService, DocumentService>();

            return services;
        }

        /// <summary>
        /// Registration of services used for database handling.
        /// </summary>
        /// <param name="services">Current service collection.</param>
        /// <param name="connectionString">Database connection string.</param>
        /// <returns>Enhanced service collection.</returns>
        public static IServiceCollection AddDatabase(this IServiceCollection services, string connectionString)
        {
            services.AddScoped<IDbConnectionFactory>(_ => new NpgsqlConnectionFactory(connectionString));
            services.AddDbContext<SsDbContext>(options => options.UseNpgsql(connectionString));

            return services;
        }
    }
}
