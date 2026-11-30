using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rumos.RecipeHub.Data;
using Rumos.RecipeHub.Services.Implementations;
using Rumos.RecipeHub.Services.Interfaces;

namespace Rumos.RecipeHub.IoC;

public static class DependencyInjection
{
    public static void AddRecipeHubServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRecipeService, RecipeService>();
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<IRatingService, RatingService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAccountRoleService, AccountRoleService>();

        var connectionString = configuration.GetConnectionString("RecipeHub");

        services.AddDbContext<ApplicationContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });
    }

    public static void Seed(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var passwordService = scope.ServiceProvider.GetRequiredService<IPasswordService>();

        context.Database.Migrate();

        if (!context.Users.Any())
        {
            context.SeedData(passwordService.HashPassword);
            context.SaveChanges();
        }
    }
}
