using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Garden.Infrastructure
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<GardenDbContext>
    {
        public GardenDbContext CreateDbContext(string[] args)
        {
            // Configuração para encontrar o appsettings.json
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../Garden.Api"))
                .AddJsonFile("appsettings.json")
                .Build();

            var builder = new DbContextOptionsBuilder<GardenDbContext>();
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            builder.UseSqlServer(connectionString);

            return new GardenDbContext(builder.Options);
        }
    }
}