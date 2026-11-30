using Rumos.RecipeHub.Domain.Constants;
using Rumos.RecipeHub.Services.Interfaces;

namespace Rumos.RecipeHub.Tests;

public sealed class TestUserResolver : IUserResolverService
{
    public bool IsAuthenticated { get; set; }
    public bool IsAdmin { get; set; }
    public int UserId { get; set; }

    public int GetById() => UserId;

    public string? GetFullName() => "Test User";

    public string? GetUserName() => "testuser";

    public string? GetRole() => IsAdmin ? AppRoles.Admin : AppRoles.User;
}
