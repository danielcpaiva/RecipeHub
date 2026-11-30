using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Rumos.RecipeHub.Data;

public class ApplicationContextFactory : IDesignTimeDbContextFactory<ApplicationContext>
{
    public const string DefaultConnectionString =
        "Server=localhost;Database=RecipeHub;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

    public ApplicationContext CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory();
        var apiPath = Path.GetFullPath(Path.Combine(basePath, "..", "Rumos.RecipeHub.WebAPI"));

        if (!File.Exists(Path.Combine(apiPath, "appsettings.json")))
        {
            apiPath = basePath;
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiPath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("RecipeHub") ?? DefaultConnectionString;
        var options = new DbContextOptionsBuilder<ApplicationContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new ApplicationContext(options);
    }
}
