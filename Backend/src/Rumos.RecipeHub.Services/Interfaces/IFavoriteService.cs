using Rumos.RecipeHub.Services.Dtos;

namespace Rumos.RecipeHub.Services.Interfaces;

public interface IFavoriteService
{
    Task<IReadOnlyList<FavoriteDto>> GetMineAsync();
    Task<FavoriteDto> AddAsync(int recipeId);
    Task RemoveAsync(int recipeId);
}
