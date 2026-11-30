using Microsoft.EntityFrameworkCore;
using Rumos.RecipeHub.Data;
using Rumos.RecipeHub.Services.Dtos;
using Rumos.RecipeHub.Services.Exceptions;
using Rumos.RecipeHub.Services.Interfaces;
using Rumos.RecipeHub.Services.Mappers;

namespace Rumos.RecipeHub.Services.Implementations;

public class FavoriteService(ApplicationContext context, IUserResolverService userResolver) : IFavoriteService
{
    public async Task<IReadOnlyList<FavoriteDto>> GetMineAsync()
    {
        var userId = GetCurrentUserId();

        var favorites = await context.Favorites
            .AsNoTracking()
            .Include(favorite => favorite.Recipe)
            .Where(favorite => favorite.UserId == userId)
            .OrderBy(favorite => favorite.Recipe.Title)
            .ToListAsync();

        return favorites.Select(DtoMapper.ToDto).ToList();
    }

    public async Task<FavoriteDto> AddAsync(int recipeId)
    {
        var user = await GetCurrentUserAsync();
        var recipe = await GetRecipeWithFavoritesAsync(recipeId);
        var favorite = recipe.AddFavorite(user);
        await context.SaveChangesAsync();
        favorite.Recipe = recipe;
        return DtoMapper.ToDto(favorite);
    }

    public async Task RemoveAsync(int recipeId)
    {
        var user = await GetCurrentUserAsync();
        var recipe = await GetRecipeWithFavoritesAsync(recipeId);
        recipe.RemoveFavorite(user);
        await context.SaveChangesAsync();
    }

    private async Task<Domain.Model.Recipe> GetRecipeWithFavoritesAsync(int recipeId)
    {
        if (recipeId <= 0)
        {
            throw new ServiceException("Recipe ID must be greater than zero.");
        }

        var recipe = await context.Recipes
            .Include(existingRecipe => existingRecipe.Favorites)
            .SingleOrDefaultAsync(existingRecipe => existingRecipe.Id == recipeId);

        if (recipe is null)
        {
            throw new ServiceNotFoundException("Recipe was not found.");
        }

        return recipe;
    }

    private int GetCurrentUserId()
    {
        if (!userResolver.IsAuthenticated)
        {
            throw new InvalidCredentialsException("Authentication is required.");
        }

        return userResolver.GetById();
    }

    private async Task<Domain.Model.User> GetCurrentUserAsync()
    {
        var userId = GetCurrentUserId();
        var user = await context.Users
            .SingleOrDefaultAsync(existingUser => existingUser.Id == userId);

        if (user is null)
        {
            throw new ServiceNotFoundException("User was not found.");
        }

        return user;
    }
}
