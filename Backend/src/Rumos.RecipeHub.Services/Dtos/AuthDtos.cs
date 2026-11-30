namespace Rumos.RecipeHub.Services.Dtos;

public class LoginDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public required UserDto User { get; set; }
    public required string AccessToken { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
}

public class TokenDto
{
    public required string AccessToken { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
}

public class RegisterUserDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
