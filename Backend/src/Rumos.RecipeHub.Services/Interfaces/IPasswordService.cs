using Rumos.RecipeHub.Domain.Model;

namespace Rumos.RecipeHub.Services.Interfaces;

public interface IPasswordService
{
    string HashPassword(Account account, string password);
    bool VerifyPassword(Account account, string password);
}
