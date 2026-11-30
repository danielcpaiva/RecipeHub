using Rumos.RecipeHub.Services.Dtos;

namespace Rumos.RecipeHub.Services.Interfaces;

public interface IAuthenticationService
{
    Task<UserDto> LoginAsync(string username, string password);
    Task<UserDto> RegisterAsync(RegisterUserDto registerUserDto);
}
