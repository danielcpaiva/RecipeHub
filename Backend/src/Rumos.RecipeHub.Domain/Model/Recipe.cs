using Rumos.RecipeHub.Domain.Constants;
using Rumos.RecipeHub.Domain.Exceptions;
using Rumos.RecipeHub.Domain.Model.Common;
using Rumos.RecipeHub.Domain.Model.Enums;

namespace Rumos.RecipeHub.Domain.Model;

public class Recipe : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public int DurationInMinutes { get; set; }
    public Difficulty Difficulty { get; set; }
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public Status Status { get; set; } = Status.Draft;
    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<Ingredient> Ingredients { get; set; } = [];
    public List<Step> Steps { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
    public List<Comment> Comments { get; set; } = [];
    public List<Rating> Ratings { get; private set; } = [];
    public List<Favorite> Favorites { get; set; } = [];

    private Recipe()
    {
    }

    public Recipe(
        string title,
        string description,
        string instructions,
        int durationInMinutes,
        Difficulty difficulty,
        User author,
        IEnumerable<Ingredient> ingredients,
        IEnumerable<Step> steps,
        IEnumerable<Category> categories) : this()
    {
        ArgumentNullException.ThrowIfNull(author);
        Author = author;
        CreatedAt = DateTime.UtcNow;
        Status = Status.Draft;
        ApplyContent(title, description, instructions, durationInMinutes, difficulty, ingredients, steps, categories);
    }

    public void Edit(
        string title,
        string description,
        string instructions,
        int durationInMinutes,
        Difficulty difficulty,
        IEnumerable<Ingredient> ingredients,
        IEnumerable<Step> steps,
        IEnumerable<Category> categories)
    {
        ApplyContent(title, description, instructions, durationInMinutes, difficulty, ingredients, steps, categories);

        if (Status == Status.Approved)
        {
            Status = Status.Pending;
            ReviewedBy = null;
            ReviewedById = null;
            ReviewedAt = null;
            RejectionReason = null;
        }
    }

    public void Submit()
    {
        if (Status is not (Status.Draft or Status.Rejected))
        {
            throw new InvalidRecipeException("Only draft or rejected recipes can be submitted.");
        }

        if (Ingredients.Count == 0)
        {
            throw new InvalidRecipeException("A recipe needs at least one ingredient before it can be submitted.");
        }

        if (string.IsNullOrWhiteSpace(Instructions))
        {
            throw new InvalidRecipeException("Instructions are required before a recipe can be submitted.");
        }

        if (Categories.Count == 0)
        {
            throw new InvalidRecipeException("A recipe needs at least one category before it can be submitted.");
        }

        Status = Status.Pending;
        RejectionReason = null;
        ReviewedBy = null;
        ReviewedById = null;
        ReviewedAt = null;
    }

    public void Approve(User reviewer)
    {
        EnsurePendingReview();
        EnsureReviewer(reviewer);
        Status = Status.Approved;
        ReviewedBy = reviewer;

        if (reviewer.Id > 0)
        {
            ReviewedById = reviewer.Id;
        }

        ReviewedAt = DateTime.UtcNow;
        RejectionReason = null;
    }

    public void Reject(User reviewer, string reason)
    {
        EnsurePendingReview();
        EnsureReviewer(reviewer);

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new InvalidRecipeException("Rejection reason is required.");
        }

        var normalizedReason = reason.Trim();

        if (normalizedReason.Length > 500)
        {
            throw new InvalidRecipeException("Rejection reason must be at most 500 characters long.");
        }

        Status = Status.Rejected;
        ReviewedBy = reviewer;

        if (reviewer.Id > 0)
        {
            ReviewedById = reviewer.Id;
        }

        ReviewedAt = DateTime.UtcNow;
        RejectionReason = normalizedReason;
    }

    public void AddRating(int rating, User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        EnsureApproved("Only approved recipes can be rated.");
        Comment.EnsureActiveUser(user);

        if (rating < 1 || rating > 5)
        {
            throw new InvalidRecipeException("Rating must be between 1 and 5.");
        }

        var existing = Ratings.FirstOrDefault(current => IsSameUser(current.User, current.UserId, user));

        if (existing is null)
        {
            Ratings.Add(new Rating
            {
                Value = rating,
                User = user,
                UserId = user.Id,
                Recipe = this
            });
            return;
        }

        existing.Value = rating;
    }

    public Comment AddComment(string text, User user)
    {
        var comment = Comment.Create(text, this, user);
        Comments.Add(comment);
        return comment;
    }

    public Favorite AddFavorite(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        EnsureApproved("Only approved recipes can be added to favorites.");
        Comment.EnsureActiveUser(user);

        if (Favorites.Any(favorite => IsSameUser(favorite.User, favorite.UserId, user)))
        {
            throw new InvalidRecipeException("Recipe is already a favorite.");
        }

        var favorite = new Favorite
        {
            User = user,
            UserId = user.Id,
            Recipe = this
        };

        Favorites.Add(favorite);
        return favorite;
    }

    public void RemoveFavorite(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var favorite = Favorites.FirstOrDefault(current => IsSameUser(current.User, current.UserId, user));

        if (favorite is null)
        {
            throw new InvalidRecipeException("Recipe is not a favorite.");
        }

        Favorites.Remove(favorite);
    }

    public void EnsureApproved(string message)
    {
        if (Status != Status.Approved)
        {
            throw new InvalidRecipeException(message);
        }
    }

    private void ApplyContent(
        string title,
        string description,
        string instructions,
        int durationInMinutes,
        Difficulty difficulty,
        IEnumerable<Ingredient> ingredients,
        IEnumerable<Step> steps,
        IEnumerable<Category> categories)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new InvalidRecipeException("Title is required.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new InvalidRecipeException("Description is required.");
        }

        var normalizedTitle = title.Trim();
        var normalizedDescription = description.Trim();
        var normalizedInstructions = instructions?.Trim() ?? string.Empty;

        if (normalizedTitle.Length > 120)
        {
            throw new InvalidRecipeException("Title must be at most 120 characters long.");
        }

        if (normalizedDescription.Length > 2000)
        {
            throw new InvalidRecipeException("Description must be at most 2000 characters long.");
        }

        if (normalizedInstructions.Length > 8000)
        {
            throw new InvalidRecipeException("Instructions must be at most 8000 characters long.");
        }

        if (durationInMinutes <= 0)
        {
            throw new InvalidRecipeException("Duration must be greater than zero.");
        }

        if (!Enum.IsDefined(difficulty))
        {
            throw new InvalidRecipeException("Difficulty is invalid.");
        }

        var ingredientList = ingredients?.ToList() ?? throw new InvalidRecipeException("Ingredients are required.");
        var stepList = steps?.ToList() ?? [];
        var categoryList = categories?.Where(category => category is not null).Distinct().ToList()
            ?? throw new InvalidRecipeException("Categories are required.");

        if (categoryList.Count == 0)
        {
            throw new InvalidRecipeException("A recipe needs at least one category.");
        }

        var orders = new HashSet<int>();

        foreach (var step in stepList)
        {
            if (!orders.Add(step.Order))
            {
                throw new InvalidRecipeException("Step order must be unique.");
            }
        }

        Title = normalizedTitle;
        Description = normalizedDescription;
        Instructions = normalizedInstructions;
        DurationInMinutes = durationInMinutes;
        Difficulty = difficulty;
        Ingredients.Clear();
        Ingredients.AddRange(ingredientList);
        Steps.Clear();
        Steps.AddRange(stepList);
        Categories.Clear();
        Categories.AddRange(categoryList);
    }

    private void EnsurePendingReview()
    {
        if (Status != Status.Pending)
        {
            throw new InvalidRecipeException("Only pending recipes can be reviewed.");
        }
    }

    private static void EnsureReviewer(User reviewer)
    {
        ArgumentNullException.ThrowIfNull(reviewer);

        if (reviewer.Account.Role != AppRoles.Admin)
        {
            throw new InvalidRecipeException("Only an administrator can review a recipe.");
        }
    }

    private static bool IsSameUser(User? currentUser, int currentUserId, User user)
    {
        if (ReferenceEquals(currentUser, user))
        {
            return true;
        }

        return user.Id > 0 && currentUserId == user.Id;
    }
}
