using Rumos.RecipeHub.Domain.Model.Common;

namespace Rumos.RecipeHub.Domain.Model;

public class Rating : Entity
{
    public int Value { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
}
