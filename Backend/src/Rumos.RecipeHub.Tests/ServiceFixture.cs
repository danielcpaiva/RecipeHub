using Microsoft.EntityFrameworkCore;
using Rumos.RecipeHub.Data;
using Rumos.RecipeHub.Domain.Constants;
using Rumos.RecipeHub.Domain.Model;
using Rumos.RecipeHub.Domain.Model.Enums;
using Rumos.RecipeHub.Services.Implementations;

namespace Rumos.RecipeHub.Tests;

internal sealed class ServiceFixture : IDisposable
{
    public ServiceFixture()
    {
        Context = new ApplicationContext(
            new DbContextOptionsBuilder<ApplicationContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);
        Passwords = new PasswordService();
        Resolver = new TestUserResolver();
        Users = new UserService(Context, Passwords, Resolver);
        Auth = new AuthenticationService(Context, Passwords, Users);
        Recipes = new RecipeService(Context, Resolver);
        Categories = new CategoryService(Context, Resolver);
        Comments = new CommentService(Context, Resolver);
        Ratings = new RatingService(Context, Resolver);
        Favorites = new FavoriteService(Context, Resolver);
    }

    public ApplicationContext Context { get; }
    public PasswordService Passwords { get; }
    public TestUserResolver Resolver { get; }
    public UserService Users { get; }
    public AuthenticationService Auth { get; }
    public RecipeService Recipes { get; }
    public CategoryService Categories { get; }
    public CommentService Comments { get; }
    public RatingService Ratings { get; }
    public FavoriteService Favorites { get; }

    public void Dispose() => Context.Dispose();

    public User AddUser(string username, string role = AppRoles.User, bool blocked = false)
    {
        var user = new User("Test User", username + "@recipehub.local", username, "Password1!", role);
        if (blocked)
        {
            user.SetBlocked(true);
        }

        user.Account.PasswordHash = Passwords.HashPassword(user.Account, "Password1!");
        Context.Users.Add(user);
        Context.SaveChanges();
        return user;
    }

    public Category AddCategory(string title = "Sopas")
    {
        var category = new Category(title);
        Context.Categories.Add(category);
        Context.SaveChanges();
        return category;
    }

    public Recipe AddRecipe(string title, User author, Category category, Status status, User? reviewer)
    {
        var recipe = new Recipe(
            title,
            "Sopa tradicional.",
            "Coza a batata.",
            40,
            Difficulty.Easy,
            author,
            [Ingredient.Create("Couve", 100, IngredientUnit.Grams)],
            [Step.Create("Cozer", "Coza a batata.", 1)],
            [category]);

        if (status != Status.Draft)
        {
            recipe.Submit();
        }

        if (status == Status.Approved)
        {
            recipe.Approve(reviewer ?? throw new InvalidOperationException("An approved recipe needs a reviewer."));
        }

        Context.Recipes.Add(recipe);
        Context.SaveChanges();
        return recipe;
    }

    public void SignIn(User user, bool admin)
    {
        Resolver.IsAuthenticated = true;
        Resolver.IsAdmin = admin;
        Resolver.UserId = user.Id;
    }
}
