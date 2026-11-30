using Microsoft.EntityFrameworkCore;
using Rumos.RecipeHub.Data;
using Rumos.RecipeHub.Domain.Model;
using Rumos.RecipeHub.Domain.Model.Enums;
using Rumos.RecipeHub.Services.Dtos;
using Rumos.RecipeHub.Services.Exceptions;
using Rumos.RecipeHub.Services.Interfaces;
using Rumos.RecipeHub.Services.Mappers;

namespace Rumos.RecipeHub.Services.Implementations;

public class CommentService(ApplicationContext context, IUserResolverService userResolver) : ICommentService
{
    public async Task<IReadOnlyList<CommentDto>> GetByRecipeAsync(int recipeId)
    {
        var recipe = await FindRecipeAsync(recipeId);

        if (!CanView(recipe))
        {
            throw new ServiceNotFoundException("Recipe was not found.");
        }

        var comments = await context.Comments
            .AsNoTracking()
            .Include(comment => comment.User)
            .Where(comment => comment.RecipeId == recipeId)
            .OrderBy(comment => comment.CreatedAt)
            .ToListAsync();

        return comments.Select(DtoMapper.ToDto).ToList();
    }

    public async Task<CommentDto> CreateAsync(int recipeId, CommentWriteDto request)
    {
        if (request is null)
        {
            throw new ServiceException("Comment data is required.");
        }

        var recipe = await FindRecipeAsync(recipeId);
        var user = await GetCurrentUserAsync();
        var comment = Comment.Create(request.Text, recipe, user);
        context.Comments.Add(comment);
        await context.SaveChangesAsync();

        return DtoMapper.ToDto(comment);
    }

    public async Task DeleteAsync(int recipeId, int commentId)
    {
        if (commentId <= 0)
        {
            throw new ServiceException("Comment ID must be greater than zero.");
        }

        var comment = await context.Comments
            .SingleOrDefaultAsync(existingComment => existingComment.Id == commentId && existingComment.RecipeId == recipeId);

        if (comment is null)
        {
            throw new ServiceNotFoundException("Comment was not found.");
        }

        if (!userResolver.IsAdmin && userResolver.GetById() != comment.UserId)
        {
            throw new ServiceForbiddenException("You can only delete your own comments.");
        }

        context.Comments.Remove(comment);
        await context.SaveChangesAsync();
    }

    private async Task<Recipe> FindRecipeAsync(int recipeId)
    {
        if (recipeId <= 0)
        {
            throw new ServiceException("Recipe ID must be greater than zero.");
        }

        var recipe = await context.Recipes
            .SingleOrDefaultAsync(existingRecipe => existingRecipe.Id == recipeId);

        if (recipe is null)
        {
            throw new ServiceNotFoundException("Recipe was not found.");
        }

        return recipe;
    }

    private async Task<User> GetCurrentUserAsync()
    {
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

        if (user.IsBlocked)
        {
            throw new ServiceForbiddenException("Blocked users cannot comment.");
        }

        return user;
    }

    private bool CanView(Recipe recipe)
    {
        if (recipe.Status == Status.Approved)
        {
            return true;
        }

        if (!userResolver.IsAuthenticated)
        {
            return false;
        }

        return userResolver.IsAdmin || userResolver.GetById() == recipe.AuthorId;
    }
}
