using Microsoft.EntityFrameworkCore;
using Rumos.RecipeHub.Data;
using Rumos.RecipeHub.Services.Interfaces;

namespace Rumos.RecipeHub.Services.Implementations;

public class AccountRoleService(ApplicationContext context) : IAccountRoleService
{
    public Task<AccountAccess?> GetAccessAsync(int userId)
    {
        return context.Users
            .AsNoTracking()
            .Where(user => user.Id == userId)
            .Select(user => new AccountAccess(user.Account.Role, user.IsBlocked))
            .SingleOrDefaultAsync();
    }
}
