using Rumos.RecipeHub.Services.Dtos;

namespace Rumos.RecipeHub.Services.Interfaces;

public interface ITokenService
{
    TokenDto GenerateToken(UserDto userDto);
}
