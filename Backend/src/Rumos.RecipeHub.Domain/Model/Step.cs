using Rumos.RecipeHub.Domain.Exceptions;
using Rumos.RecipeHub.Domain.Model.Common;

namespace Rumos.RecipeHub.Domain.Model;

public class Step : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Order { get; set; }
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;

    public static Step Create(string title, string description, int order)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new InvalidRecipeException("Step title is required.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new InvalidRecipeException("Step description is required.");
        }

        if (order < 1)
        {
            throw new InvalidRecipeException("Step order must be greater than zero.");
        }

        var normalizedTitle = title.Trim();
        var normalizedDescription = description.Trim();

        if (normalizedTitle.Length > 120)
        {
            throw new InvalidRecipeException("Step title must be at most 120 characters long.");
        }

        if (normalizedDescription.Length > 2000)
        {
            throw new InvalidRecipeException("Step description must be at most 2000 characters long.");
        }

        return new Step
        {
            Title = normalizedTitle,
            Description = normalizedDescription,
            Order = order
        };
    }
}
