using Rumos.RecipeHub.Services.Dtos;

namespace Rumos.RecipeHub.Services.Interfaces;

public interface ICommentService
{
    Task<IReadOnlyList<CommentDto>> GetByRecipeAsync(int recipeId);
    Task<CommentDto> CreateAsync(int recipeId, CommentWriteDto request);
    Task DeleteAsync(int recipeId, int commentId);
}
