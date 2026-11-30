using Rumos.RecipeHub.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Rumos.RecipeHub.Data;

public class ApplicationContext(DbContextOptions<ApplicationContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Account> Accounts { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Step> Steps { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<Favorite> Favorites { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);
    }

    public void SeedData(Func<Account, string, string> hashPassword)
    {
        var seedData = MemoryDomainSeeder.CreateSeedData();

        foreach (var entry in seedData.Users)
        {
            entry.User.Account.PasswordHash = hashPassword(entry.User.Account, entry.Password);
        }

        Categories.AddRange(seedData.Categories);
        Users.AddRange(seedData.Users.Select(entry => entry.User));
    }
}
