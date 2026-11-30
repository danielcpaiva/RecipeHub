using Rumos.RecipeHub.Domain.Model.Enums;

namespace Rumos.RecipeHub.Services.Dtos;

public class IngredientDto
{
    public string Title { get; set; } = string.Empty;
    public double Quantity { get; set; }
    public IngredientUnit Unit { get; set; }
}

public class StepDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Order { get; set; }
}

public class CategoryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
}

public class CategoryWriteDto
{
    public string Title { get; set; } = string.Empty;
}

public class RecipeWriteDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public int DurationInMinutes { get; set; }
    public Difficulty Difficulty { get; set; }
    public List<int> CategoryIds { get; set; } = [];
    public List<IngredientDto> Ingredients { get; set; } = [];
    public List<StepDto> Steps { get; set; } = [];
}

public class RecipeReadDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public int DurationInMinutes { get; set; }
    public Difficulty Difficulty { get; set; }
    public Status Status { get; set; }
    public int AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public int? ReviewedById { get; set; }
    public string? ReviewedByName { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public double? AverageRating { get; set; }
    public int RatingCount { get; set; }
    public List<CategoryDto> Categories { get; set; } = [];
    public List<IngredientDto> Ingredients { get; set; } = [];
    public List<StepDto> Steps { get; set; } = [];
}

public class RecipeSearchDto
{
    public string? Title { get; set; }
    public int? CategoryId { get; set; }
    public Difficulty? Difficulty { get; set; }
    public int? MaxDuration { get; set; }
    public string? Ingredient { get; set; }
    public Status? Status { get; set; }
    public bool Mine { get; set; }
}

public class RejectRecipeDto
{
    public string Reason { get; set; } = string.Empty;
}

public class CommentDto
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public int RecipeId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CommentWriteDto
{
    public string Text { get; set; } = string.Empty;
}

public class RatingWriteDto
{
    public int Value { get; set; }
}

public class FavoriteDto
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public string RecipeTitle { get; set; } = string.Empty;
    public Status RecipeStatus { get; set; }
}
