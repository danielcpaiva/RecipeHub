using Rumos.RecipeHub.Domain.Exceptions;
using Rumos.RecipeHub.Domain.Model.Common;

namespace Rumos.RecipeHub.Domain.Model;

public class Comment : Entity
{
    public string Text { get; set; } = string.Empty;
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public static Comment Create(string text, Recipe recipe, User user)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentNullException.ThrowIfNull(user);
        recipe.EnsureApproved("Only approved recipes can receive comments.");
        EnsureActiveUser(user);

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidRecipeException("Comment text is required.");
        }

        var normalizedText = text.Trim();

        if (normalizedText.Length > 1000)
        {
            throw new InvalidRecipeException("Comment text must be at most 1000 characters long.");
        }

        return new Comment
        {
            Text = normalizedText,
            Recipe = recipe,
            User = user,
            CreatedAt = DateTime.UtcNow
        };
    }

    internal static void EnsureActiveUser(User user)
    {
        if (user.IsBlocked)
        {
            throw new InvalidRecipeException("Blocked users cannot change recipe content.");
        }
    }
}
