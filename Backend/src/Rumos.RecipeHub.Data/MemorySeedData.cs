using Rumos.RecipeHub.Domain.Model;

namespace Rumos.RecipeHub.Data;

public class SeedUser
{
    public required User User { get; init; }
    public required string Password { get; init; }
}

public class MemorySeedData
{
    public List<SeedUser> Users { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
    public List<Recipe> Recipes { get; set; } = [];
}
