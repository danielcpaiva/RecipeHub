using Rumos.RecipeHub.Services.Dtos;

namespace Rumos.RecipeHub.Services.Interfaces;

public interface IUserService
{
    Task<IReadOnlyList<UserReadDto>> GetAllAsync();
    Task<UserReadDto> GetByIdAsync(int id);
    Task<UserReadDto> RegisterAsync(RegisterUserDto request);
    Task UpdateAsync(int id, UserUpdateDto request);
    Task SetBlockedAsync(int id, BlockUserDto request);
    Task ChangeRoleAsync(int id, ChangeRoleDto request);
    Task DeleteAsync(int id);
}
