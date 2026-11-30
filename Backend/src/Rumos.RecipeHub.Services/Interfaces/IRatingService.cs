using Rumos.RecipeHub.Services.Dtos;

namespace Rumos.RecipeHub.Services.Interfaces;

public interface IRatingService
{
    Task<RecipeReadDto> RateAsync(int recipeId, RatingWriteDto request);
}
