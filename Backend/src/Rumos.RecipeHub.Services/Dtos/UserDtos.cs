namespace Rumos.RecipeHub.Services.Dtos;

public class UserReadDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsBlocked { get; set; }
}

public class UserUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; }
}

public class ChangeRoleDto
{
    public string Role { get; set; } = string.Empty;
}

public class BlockUserDto
{
    public bool IsBlocked { get; set; }
}
