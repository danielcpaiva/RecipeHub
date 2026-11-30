using Rumos.RecipeHub.Domain.Model;
using Rumos.RecipeHub.Services.Dtos;

namespace Rumos.RecipeHub.Services.Mappers;

public static class DtoMapper
{
    public static UserDto ToUserDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FullName = user.Name,
            Username = user.Account.Username,
            Role = user.Account.Role
        };
    }

    public static UserReadDto ToUserReadDto(User user)
    {
        return new UserReadDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Username = user.Account.Username,
            Role = user.Account.Role,
            IsBlocked = user.IsBlocked
        };
    }

    public static CategoryDto ToDto(Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Title = category.Title
        };
    }

    public static RecipeReadDto ToDto(Recipe recipe)
    {
        var average = recipe.Ratings.Count == 0
            ? (double?)null
            : Math.Round(recipe.Ratings.Average(rating => rating.Value), 2);

        return new RecipeReadDto
        {
            Id = recipe.Id,
            Title = recipe.Title,
            Description = recipe.Description,
            Instructions = recipe.Instructions,
            DurationInMinutes = recipe.DurationInMinutes,
            Difficulty = recipe.Difficulty,
            Status = recipe.Status,
            AuthorId = recipe.AuthorId > 0 ? recipe.AuthorId : recipe.Author.Id,
            AuthorName = recipe.Author.Name,
            ReviewedById = recipe.ReviewedById,
            ReviewedByName = recipe.ReviewedBy?.Name,
            ReviewedAt = recipe.ReviewedAt,
            RejectionReason = recipe.RejectionReason,
            CreatedAt = recipe.CreatedAt,
            AverageRating = average,
            RatingCount = recipe.Ratings.Count,
            Categories = recipe.Categories
                .OrderBy(category => category.Title)
                .Select(ToDto)
                .ToList(),
            Ingredients = recipe.Ingredients
                .OrderBy(ingredient => ingredient.Id)
                .Select(ingredient => new IngredientDto
                {
                    Title = ingredient.Title,
                    Quantity = ingredient.Quantity,
                    Unit = ingredient.Unit
                })
                .ToList(),
            Steps = recipe.Steps
                .OrderBy(step => step.Order)
                .Select(step => new StepDto
                {
                    Title = step.Title,
                    Description = step.Description,
                    Order = step.Order
                })
                .ToList()
        };
    }

    public static CommentDto ToDto(Comment comment)
    {
        return new CommentDto
        {
            Id = comment.Id,
            Text = comment.Text,
            RecipeId = comment.RecipeId > 0 ? comment.RecipeId : comment.Recipe.Id,
            UserId = comment.UserId > 0 ? comment.UserId : comment.User.Id,
            UserName = comment.User.Name,
            CreatedAt = comment.CreatedAt
        };
    }

    public static FavoriteDto ToDto(Favorite favorite)
    {
        return new FavoriteDto
        {
            Id = favorite.Id,
            RecipeId = favorite.RecipeId > 0 ? favorite.RecipeId : favorite.Recipe.Id,
            RecipeTitle = favorite.Recipe.Title,
            RecipeStatus = favorite.Recipe.Status
        };
    }
}
