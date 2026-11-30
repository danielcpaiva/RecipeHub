using Microsoft.EntityFrameworkCore;
using Rumos.RecipeHub.Data;
using Rumos.RecipeHub.Domain.Model;
using Rumos.RecipeHub.Domain.Model.Enums;
using Rumos.RecipeHub.Services.Dtos;
using Rumos.RecipeHub.Services.Exceptions;
using Rumos.RecipeHub.Services.Interfaces;
using Rumos.RecipeHub.Services.Mappers;

namespace Rumos.RecipeHub.Services.Implementations;

public class RecipeService(ApplicationContext context, IUserResolverService userResolver) : IRecipeService
{
    public async Task<IReadOnlyList<RecipeReadDto>> SearchAsync(RecipeSearchDto search)
    {
        search ??= new RecipeSearchDto();

        var query = ReadQuery();

        if (search.Mine)
        {
            if (!userResolver.IsAuthenticated)
            {
                throw new InvalidCredentialsException("Authentication is required.");
            }

            var authorId = userResolver.GetById();
            query = query.Where(recipe => recipe.AuthorId == authorId);

            if (search.Status.HasValue)
            {
                query = query.Where(recipe => recipe.Status == search.Status);
            }
        }
        else if (userResolver.IsAdmin)
        {
            if (search.Status.HasValue)
            {
                query = query.Where(recipe => recipe.Status == search.Status);
            }
        }
        else
        {
            query = query.Where(recipe => recipe.Status == Status.Approved);
        }

        if (!string.IsNullOrWhiteSpace(search.Title))
        {
            var title = search.Title.Trim();
            query = query.Where(recipe => recipe.Title.Contains(title));
        }

        if (search.CategoryId.HasValue)
        {
            var categoryId = search.CategoryId.Value;
            query = query.Where(recipe => recipe.Categories.Any(category => category.Id == categoryId));
        }

        if (search.Difficulty.HasValue)
        {
            if (!Enum.IsDefined(search.Difficulty.Value))
            {
                throw new ServiceException("Difficulty is invalid.");
            }

            query = query.Where(recipe => recipe.Difficulty == search.Difficulty);
        }

        if (search.MaxDuration.HasValue)
        {
            if (search.MaxDuration.Value <= 0)
            {
                throw new ServiceException("Max duration must be greater than zero.");
            }

            var maxDuration = search.MaxDuration.Value;
            query = query.Where(recipe => recipe.DurationInMinutes <= maxDuration);
        }

        if (!string.IsNullOrWhiteSpace(search.Ingredient))
        {
            var ingredient = search.Ingredient.Trim();
            query = query.Where(recipe => recipe.Ingredients.Any(item => item.Title.Contains(ingredient)));
        }

        var recipes = await query
            .OrderBy(recipe => recipe.Title)
            .ToListAsync();

        return recipes.Select(DtoMapper.ToDto).ToList();
    }

    public async Task<IReadOnlyList<RecipeReadDto>> GetAllAsync()
    {
        EnsureAdmin();

        var recipes = await ReadQuery()
            .OrderBy(recipe => recipe.Title)
            .ToListAsync();

        return recipes.Select(DtoMapper.ToDto).ToList();
    }

    public async Task<RecipeReadDto> GetByIdAsync(int id)
    {
        ValidatePositiveId(id);

        var recipe = await ReadQuery()
            .SingleOrDefaultAsync(existingRecipe => existingRecipe.Id == id);

        if (recipe is null || !CanView(recipe))
        {
            throw new ServiceNotFoundException("Recipe was not found.");
        }

        return DtoMapper.ToDto(recipe);
    }

    public async Task<RecipeReadDto> CreateAsync(RecipeWriteDto request)
    {
        var author = await GetCurrentUserAsync();
        var recipe = await BuildRecipeAsync(request, author);
        author.Recipes.Add(recipe);
        context.Recipes.Add(recipe);
        await context.SaveChangesAsync();

        return await GetByIdAsync(recipe.Id);
    }

    public async Task UpdateAsync(int id, RecipeWriteDto request)
    {
        var recipe = await GetManageableRecipeAsync(id);
        var content = await BuildContentAsync(request);
        recipe.Edit(
            request.Title,
            request.Description,
            request.Instructions,
            request.DurationInMinutes,
            request.Difficulty,
            content.Ingredients,
            content.Steps,
            content.Categories);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var recipe = await GetManageableRecipeAsync(id);
        context.Recipes.Remove(recipe);
        await context.SaveChangesAsync();
    }

    public async Task SubmitAsync(int id)
    {
        var recipe = await GetManageableRecipeAsync(id);
        recipe.Submit();
        await context.SaveChangesAsync();
    }

    public async Task ApproveAsync(int id)
    {
        EnsureAdmin();
        var recipe = await GetTrackedRecipeAsync(id);
        var reviewer = await GetCurrentUserAsync();
        recipe.Approve(reviewer);
        await context.SaveChangesAsync();
    }

    public async Task RejectAsync(int id, RejectRecipeDto request)
    {
        EnsureAdmin();

        if (request is null)
        {
            throw new ServiceException("Rejection data is required.");
        }

        var recipe = await GetTrackedRecipeAsync(id);
        var reviewer = await GetCurrentUserAsync();
        recipe.Reject(reviewer, request.Reason);
        await context.SaveChangesAsync();
    }

    private IQueryable<Recipe> ReadQuery()
    {
        return context.Recipes
            .AsNoTracking()
            .Include(recipe => recipe.Author)
            .Include(recipe => recipe.ReviewedBy)
            .Include(recipe => recipe.Categories)
            .Include(recipe => recipe.Ingredients)
            .Include(recipe => recipe.Steps)
            .Include(recipe => recipe.Ratings);
    }

    private async Task<Recipe> GetTrackedRecipeAsync(int id)
    {
        ValidatePositiveId(id);

        var recipe = await context.Recipes
            .Include(existingRecipe => existingRecipe.Ingredients)
            .Include(existingRecipe => existingRecipe.Steps)
            .Include(existingRecipe => existingRecipe.Categories)
            .Include(existingRecipe => existingRecipe.Author)
            .SingleOrDefaultAsync(existingRecipe => existingRecipe.Id == id);

        if (recipe is null)
        {
            throw new ServiceNotFoundException("Recipe was not found.");
        }

        return recipe;
    }

    private async Task<Recipe> GetManageableRecipeAsync(int id)
    {
        var recipe = await GetTrackedRecipeAsync(id);
        EnsureCanManage(recipe);
        return recipe;
    }

    private async Task<Recipe> BuildRecipeAsync(RecipeWriteDto request, User author)
    {
        if (request is null)
        {
            throw new ServiceException("Recipe data is required.");
        }

        var content = await BuildContentAsync(request);
        return new Recipe(
            request.Title,
            request.Description,
            request.Instructions,
            request.DurationInMinutes,
            request.Difficulty,
            author,
            content.Ingredients,
            content.Steps,
            content.Categories);
    }

    private async Task<RecipeContent> BuildContentAsync(RecipeWriteDto request)
    {
        if (request is null)
        {
            throw new ServiceException("Recipe data is required.");
        }

        var categories = await LoadCategoriesAsync(request.CategoryIds);
        var ingredients = (request.Ingredients ?? [])
            .Select(ingredient => Ingredient.Create(ingredient.Title, ingredient.Quantity, ingredient.Unit))
            .ToList();
        var steps = (request.Steps ?? [])
            .Select(step => Step.Create(step.Title, step.Description, step.Order))
            .ToList();

        return new RecipeContent(ingredients, steps, categories);
    }

    private async Task<List<Category>> LoadCategoriesAsync(IEnumerable<int>? categoryIds)
    {
        var ids = (categoryIds ?? []).Where(id => id > 0).Distinct().ToList();

        if (ids.Count == 0)
        {
            throw new ServiceException("A recipe needs at least one category.");
        }

        var categories = await context.Categories
            .Where(category => ids.Contains(category.Id))
            .ToListAsync();

        if (categories.Count != ids.Count)
        {
            throw new ServiceException("One or more categories were not found.");
        }

        return categories;
    }

    private async Task<User> GetCurrentUserAsync()
    {
        if (!userResolver.IsAuthenticated)
        {
            throw new InvalidCredentialsException("Authentication is required.");
        }

        var userId = userResolver.GetById();
        var user = await context.Users
            .Include(existingUser => existingUser.Account)
            .SingleOrDefaultAsync(existingUser => existingUser.Id == userId);

        if (user is null)
        {
            throw new ServiceNotFoundException("User was not found.");
        }

        if (user.IsBlocked)
        {
            throw new ServiceForbiddenException("Blocked users cannot change recipes.");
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

    private void EnsureCanManage(Recipe recipe)
    {
        if (!userResolver.IsAuthenticated)
        {
            throw new InvalidCredentialsException("Authentication is required.");
        }

        if (userResolver.IsAdmin || userResolver.GetById() == recipe.AuthorId)
        {
            return;
        }

        throw new ServiceForbiddenException("You can only manage your own recipes.");
    }

    private void EnsureAdmin()
    {
        if (!userResolver.IsAdmin)
        {
            throw new ServiceForbiddenException("Administrator access is required.");
        }
    }

    private static void ValidatePositiveId(int id)
    {
        if (id <= 0)
        {
            throw new ServiceException("Recipe ID must be greater than zero.");
        }
    }

    private sealed record RecipeContent(
        List<Ingredient> Ingredients,
        List<Step> Steps,
        List<Category> Categories);
}
