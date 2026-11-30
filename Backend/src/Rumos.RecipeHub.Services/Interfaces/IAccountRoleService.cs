namespace Rumos.RecipeHub.Services.Interfaces;

public interface IAccountRoleService
{
    Task<AccountAccess?> GetAccessAsync(int userId);
}

public sealed record AccountAccess(string Role, bool IsBlocked);
