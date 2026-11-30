using Microsoft.EntityFrameworkCore;
using Rumos.RecipeHub.Data;
using Rumos.RecipeHub.Domain.Model;
using Rumos.RecipeHub.Services.Dtos;
using Rumos.RecipeHub.Services.Exceptions;
using Rumos.RecipeHub.Services.Interfaces;
using Rumos.RecipeHub.Services.Mappers;

namespace Rumos.RecipeHub.Services.Implementations;

public class CategoryService(ApplicationContext context, IUserResolverService userResolver) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync()
    {
        var categories = await context.Categories
            .AsNoTracking()
            .OrderBy(category => category.Title)
            .ToListAsync();

        return categories.Select(DtoMapper.ToDto).ToList();
    }

    public async Task<CategoryDto> GetByIdAsync(int id)
    {
        var category = await FindAsync(id);
        return DtoMapper.ToDto(category);
    }

    public async Task<CategoryDto> CreateAsync(CategoryWriteDto request)
    {
        EnsureAdmin();

        if (request is null)
        {
            throw new ServiceException("Category data is required.");
        }

        var category = new Category(request.Title);
        await EnsureUniqueTitleAsync(category.Title, null);
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return DtoMapper.ToDto(category);
    }

    public async Task UpdateAsync(int id, CategoryWriteDto request)
    {
        EnsureAdmin();

        if (request is null)
        {
            throw new ServiceException("Category data is required.");
        }

        var category = await FindTrackedAsync(id);
        category.Rename(request.Title);
        await EnsureUniqueTitleAsync(category.Title, category.Id);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        EnsureAdmin();
        var category = await FindTrackedAsync(id);

        var isUsed = await context.Recipes
            .AsNoTracking()
            .AnyAsync(recipe => recipe.Categories.Any(existingCategory => existingCategory.Id == id));

        if (isUsed)
        {
            throw new ServiceException("Category is used by recipes.");
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync();
    }

    private async Task EnsureUniqueTitleAsync(string title, int? currentId)
    {
        var taken = await context.Categories
            .AsNoTracking()
            .AnyAsync(category => category.Title == title && category.Id != (currentId ?? 0));

        if (taken)
        {
            throw new ServiceException("Category title is already in use.");
        }
    }

    private async Task<Category> FindAsync(int id)
    {
        if (id <= 0)
        {
            throw new ServiceException("Category ID must be greater than zero.");
        }

        var category = await context.Categories
            .AsNoTracking()
            .SingleOrDefaultAsync(existingCategory => existingCategory.Id == id);

        if (category is null)
        {
            throw new ServiceNotFoundException("Category was not found.");
        }

        return category;
    }

    private async Task<Category> FindTrackedAsync(int id)
    {
        if (id <= 0)
        {
            throw new ServiceException("Category ID must be greater than zero.");
        }

        var category = await context.Categories
            .SingleOrDefaultAsync(existingCategory => existingCategory.Id == id);

        if (category is null)
        {
            throw new ServiceNotFoundException("Category was not found.");
        }

        return category;
    }

    private void EnsureAdmin()
    {
        if (!userResolver.IsAdmin)
        {
            throw new ServiceForbiddenException("Administrator access is required.");
        }
    }
}
