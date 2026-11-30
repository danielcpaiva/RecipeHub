using Microsoft.EntityFrameworkCore;
using Rumos.RecipeHub.Data;
using Rumos.RecipeHub.Domain.Constants;
using Rumos.RecipeHub.Domain.Model;
using Rumos.RecipeHub.Services.Dtos;
using Rumos.RecipeHub.Services.Exceptions;
using Rumos.RecipeHub.Services.Interfaces;
using Rumos.RecipeHub.Services.Mappers;

namespace Rumos.RecipeHub.Services.Implementations;

public class UserService(
    ApplicationContext context,
    IPasswordService passwordService,
    IUserResolverService userResolver) : IUserService
{
    public async Task<IReadOnlyList<UserReadDto>> GetAllAsync()
    {
        EnsureAdmin();

        var users = await context.Users
            .AsNoTracking()
            .Include(user => user.Account)
            .OrderBy(user => user.Id)
            .ToListAsync();

        return users.Select(DtoMapper.ToUserReadDto).ToList();
    }

    public async Task<UserReadDto> GetByIdAsync(int id)
    {
        ValidatePositiveId(id, "User ID must be greater than zero.");
        EnsureSelfOrAdmin(id);

        var user = await FindReadUserAsync(id);
        return DtoMapper.ToUserReadDto(user);
    }

    public async Task<UserReadDto> RegisterAsync(RegisterUserDto request)
    {
        if (request is null)
        {
            throw new ServiceException("User data is required.");
        }

        var user = new User(request.Name, request.Email, request.Username, request.Password, AppRoles.User);
        await EnsureUniqueAccountAsync(user.Account.Username, user.Email, null);
        user.Account.PasswordHash = passwordService.HashPassword(user.Account, request.Password);

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return DtoMapper.ToUserReadDto(user);
    }

    public async Task UpdateAsync(int id, UserUpdateDto request)
    {
        ValidatePositiveId(id, "User ID must be greater than zero.");
        EnsureSelf(id);

        if (request is null)
        {
            throw new ServiceException("User data is required.");
        }

        var user = await FindTrackedUserAsync(id);
        user.ChangeName(request.Name);
        user.ChangeEmail(request.Email);

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            Account.ValidatePassword(request.Password);
            user.Account.PasswordHash = passwordService.HashPassword(user.Account, request.Password);
        }

        await EnsureUniqueAccountAsync(user.Account.Username, user.Email, user.Id);
        await context.SaveChangesAsync();
    }

    public async Task SetBlockedAsync(int id, BlockUserDto request)
    {
        ValidatePositiveId(id, "User ID must be greater than zero.");
        EnsureAdmin();
        EnsureNotSelf(id);

        if (request is null)
        {
            throw new ServiceException("Block data is required.");
        }

        var user = await FindTrackedUserAsync(id);
        user.SetBlocked(request.IsBlocked);
        await context.SaveChangesAsync();
    }

    public async Task ChangeRoleAsync(int id, ChangeRoleDto request)
    {
        ValidatePositiveId(id, "User ID must be greater than zero.");
        EnsureAdmin();
        EnsureNotSelf(id);

        if (request is null)
        {
            throw new ServiceException("Role data is required.");
        }

        var user = await FindTrackedUserAsync(id);
        user.Account.ChangeRole(request.Role);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        ValidatePositiveId(id, "User ID must be greater than zero.");
        EnsureAdmin();
        EnsureNotSelf(id);

        var user = await FindTrackedUserAsync(id);
        var authoredRecipeIds = await context.Recipes
            .Where(recipe => recipe.AuthorId == id)
            .Select(recipe => recipe.Id)
            .ToListAsync();

        var comments = await context.Comments
            .Where(comment => comment.UserId == id || authoredRecipeIds.Contains(comment.RecipeId))
            .ToListAsync();
        context.Comments.RemoveRange(comments);

        var ratings = await context.Ratings
            .Where(rating => rating.UserId == id || authoredRecipeIds.Contains(rating.RecipeId))
            .ToListAsync();
        context.Ratings.RemoveRange(ratings);

        var favorites = await context.Favorites
            .Where(favorite => favorite.UserId == id || authoredRecipeIds.Contains(favorite.RecipeId))
            .ToListAsync();
        context.Favorites.RemoveRange(favorites);

        var recipes = await context.Recipes
            .Where(recipe => recipe.AuthorId == id)
            .ToListAsync();
        context.Recipes.RemoveRange(recipes);

        var reviewedRecipes = await context.Recipes
            .Where(recipe => recipe.ReviewedById == id)
            .ToListAsync();

        foreach (var recipe in reviewedRecipes)
        {
            recipe.ReviewedBy = null;
            recipe.ReviewedById = null;
        }

        context.Users.Remove(user);
        await context.SaveChangesAsync();
    }

    private async Task EnsureUniqueAccountAsync(string username, string email, int? currentUserId)
    {
        var usernameTaken = await context.Accounts
            .AsNoTracking()
            .AnyAsync(account => account.Username == username && account.UserId != (currentUserId ?? 0));

        if (usernameTaken)
        {
            throw new ServiceException("Username is already in use.");
        }

        var emailTaken = await context.Users
            .AsNoTracking()
            .AnyAsync(user => user.Email == email && user.Id != (currentUserId ?? 0));

        if (emailTaken)
        {
            throw new ServiceException("Email is already in use.");
        }
    }

    private async Task<User> FindReadUserAsync(int id)
    {
        var user = await context.Users
            .AsNoTracking()
            .Include(existingUser => existingUser.Account)
            .SingleOrDefaultAsync(existingUser => existingUser.Id == id);

        if (user is null)
        {
            throw new ServiceNotFoundException("User was not found.");
        }

        return user;
    }

    private async Task<User> FindTrackedUserAsync(int id)
    {
        var user = await context.Users
            .Include(existingUser => existingUser.Account)
            .SingleOrDefaultAsync(existingUser => existingUser.Id == id);

        if (user is null)
        {
            throw new ServiceNotFoundException("User was not found.");
        }

        return user;
    }

    private void EnsureAdmin()
    {
        if (!userResolver.IsAdmin)
        {
            throw new ServiceForbiddenException("Administrator access is required.");
        }
    }

    private void EnsureSelf(int userId)
    {
        if (!userResolver.IsAuthenticated || userResolver.GetById() != userId)
        {
            throw new ServiceForbiddenException("You can only update your own account.");
        }
    }

    private void EnsureSelfOrAdmin(int userId)
    {
        if (userResolver.IsAdmin)
        {
            return;
        }

        if (!userResolver.IsAuthenticated || userResolver.GetById() != userId)
        {
            throw new ServiceForbiddenException("You can only access your own user.");
        }
    }

    private void EnsureNotSelf(int userId)
    {
        if (userResolver.GetById() == userId)
        {
            throw new ServiceException("You cannot change your own access.");
        }
    }

    private static void ValidatePositiveId(int id, string message)
    {
        if (id <= 0)
        {
            throw new ServiceException(message);
        }
    }
}
