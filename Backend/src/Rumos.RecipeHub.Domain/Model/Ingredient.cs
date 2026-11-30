using Rumos.RecipeHub.Domain.Exceptions;
using Rumos.RecipeHub.Domain.Model.Common;
using Rumos.RecipeHub.Domain.Model.Enums;

namespace Rumos.RecipeHub.Domain.Model;

public class Ingredient : Entity
{
    public string Title { get; set; } = string.Empty;
    public double Quantity { get; set; }
    public IngredientUnit Unit { get; set; }
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;

    public static Ingredient Create(string title, double quantity, IngredientUnit unit)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new InvalidRecipeException("Ingredient title is required.");
        }

        var normalizedTitle = title.Trim();

        if (normalizedTitle.Length > 80)
        {
            throw new InvalidRecipeException("Ingredient title must be at most 80 characters long.");
        }

        if (quantity <= 0)
        {
            throw new InvalidRecipeException("Ingredient quantity must be greater than zero.");
        }

        if (!Enum.IsDefined(unit))
        {
            throw new InvalidRecipeException("Ingredient unit is invalid.");
        }

        return new Ingredient
        {
            Title = normalizedTitle,
            Quantity = quantity,
            Unit = unit
        };
    }
}
