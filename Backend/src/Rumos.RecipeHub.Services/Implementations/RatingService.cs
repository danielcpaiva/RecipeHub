using Microsoft.EntityFrameworkCore;
using Rumos.RecipeHub.Data;
using Rumos.RecipeHub.Services.Dtos;
using Rumos.RecipeHub.Services.Exceptions;
using Rumos.RecipeHub.Services.Interfaces;
using Rumos.RecipeHub.Services.Mappers;

namespace Rumos.RecipeHub.Services.Implementations;

public class RatingService(ApplicationContext context, IUserResolverService userResolver) : IRatingService
{
    public async Task<RecipeReadDto> RateAsync(int recipeId, RatingWriteDto request)
    {
        if (recipeId <= 0)
        {
            throw new ServiceException("Recipe ID must be greater than zero.");
        }

        if (request is null)
        {
            throw new ServiceException("Rating data is required.");
        }

        if (!userResolver.IsAuthenticated)
        {
            throw new InvalidCredentialsException("Authentication is required.");
        }

        var user = await context.Users
            .SingleOrDefaultAsync(existingUser => existingUser.Id == userResolver.GetById());

        if (user is null)
        {
            throw new ServiceNotFoundException("User was not found.");
        }

        var recipe = await context.Recipes
            .Include(existingRecipe => existingRecipe.Ratings)
            .Include(existingRecipe => existingRecipe.Author)
            .Include(existingRecipe => existingRecipe.ReviewedBy)
            .Include(existingRecipe => existingRecipe.Categories)
            .Include(existingRecipe => existingRecipe.Ingredients)
            .Include(existingRecipe => existingRecipe.Steps)
            .SingleOrDefaultAsync(existingRecipe => existingRecipe.Id == recipeId);

        if (recipe is null)
        {
            throw new ServiceNotFoundException("Recipe was not found.");
        }

        recipe.AddRating(request.Value, user);
        await context.SaveChangesAsync();

        return DtoMapper.ToDto(recipe);
    }
}
