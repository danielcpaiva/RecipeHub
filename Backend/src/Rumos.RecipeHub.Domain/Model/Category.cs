using Rumos.RecipeHub.Domain.Exceptions;
using Rumos.RecipeHub.Domain.Model.Common;

namespace Rumos.RecipeHub.Domain.Model;

public class Category : Entity
{
    public string Title { get; set; } = string.Empty;
    public List<Recipe> Recipes { get; set; } = [];

    private Category()
    {
    }

    public Category(string title) : this()
    {
        Rename(title);
    }

    public void Rename(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new InvalidCategoryException("Category title is required.");
        }

        var normalizedTitle = title.Trim();

        if (normalizedTitle.Length > 60)
        {
            throw new InvalidCategoryException("Category title must be at most 60 characters long.");
        }

        Title = normalizedTitle;
    }
}
