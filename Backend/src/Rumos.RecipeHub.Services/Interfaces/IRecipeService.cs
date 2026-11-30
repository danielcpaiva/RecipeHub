using Rumos.RecipeHub.Services.Dtos;

namespace Rumos.RecipeHub.Services.Interfaces;

public interface IRecipeService
{
    Task<IReadOnlyList<RecipeReadDto>> SearchAsync(RecipeSearchDto search);
    Task<IReadOnlyList<RecipeReadDto>> GetAllAsync();
    Task<RecipeReadDto> GetByIdAsync(int id);
    Task<RecipeReadDto> CreateAsync(RecipeWriteDto request);
    Task UpdateAsync(int id, RecipeWriteDto request);
    Task DeleteAsync(int id);
    Task SubmitAsync(int id);
    Task ApproveAsync(int id);
    Task RejectAsync(int id, RejectRecipeDto request);
}
