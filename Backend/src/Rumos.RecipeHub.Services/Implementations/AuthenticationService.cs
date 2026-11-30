using Microsoft.EntityFrameworkCore;
using Rumos.RecipeHub.Data;
using Rumos.RecipeHub.Services.Dtos;
using Rumos.RecipeHub.Services.Exceptions;
using Rumos.RecipeHub.Services.Interfaces;
using Rumos.RecipeHub.Services.Mappers;

namespace Rumos.RecipeHub.Services.Implementations;

public class AuthenticationService(
    ApplicationContext context,
    IPasswordService passwordService,
    IUserService userService) : IAuthenticationService
{
    public async Task<UserDto> LoginAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidCredentialsException("Invalid credentials.");
        }

        var normalizedUsername = username.Trim().ToLower();
        var user = await context.Users
            .Include(existingUser => existingUser.Account)
            .SingleOrDefaultAsync(existingUser => existingUser.Account.Username == normalizedUsername);

        if (user is null || !passwordService.VerifyPassword(user.Account, password))
        {
            throw new InvalidCredentialsException("Invalid credentials.");
        }

        if (user.IsBlocked)
        {
            throw new InvalidCredentialsException("User is blocked.");
        }

        user.Account.PasswordHash = passwordService.HashPassword(user.Account, password);
        await context.SaveChangesAsync();

        return DtoMapper.ToUserDto(user);
    }

    public async Task<UserDto> RegisterAsync(RegisterUserDto userDto)
    {
        var created = await userService.RegisterAsync(userDto);

        return new UserDto
        {
            Id = created.Id,
            FullName = created.Name,
            Username = created.Username,
            Role = created.Role
        };
    }
}
