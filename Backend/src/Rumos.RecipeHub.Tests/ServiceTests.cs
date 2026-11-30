using Microsoft.EntityFrameworkCore;
using Rumos.RecipeHub.Domain.Constants;
using Rumos.RecipeHub.Domain.Exceptions;
using Rumos.RecipeHub.Domain.Model.Enums;
using Rumos.RecipeHub.Services.Dtos;
using Rumos.RecipeHub.Services.Exceptions;
using Xunit;

namespace Rumos.RecipeHub.Tests;

public class ServiceTests
{
    [Fact]
    public async Task LoginRejectsEmptyCredentials()
    {
        using var fixture = new ServiceFixture();

        await ThrowsAsync<InvalidCredentialsException>(
            () => fixture.Auth.LoginAsync("  ", "Password1!"),
            "Invalid credentials.");
    }

    [Fact]
    public async Task LoginRejectsAnUnknownUser()
    {
        using var fixture = new ServiceFixture();

        await ThrowsAsync<InvalidCredentialsException>(
            () => fixture.Auth.LoginAsync("missing", "Password1!"),
            "Invalid credentials.");
    }

    [Fact]
    public async Task LoginRejectsAWrongPassword()
    {
        using var fixture = new ServiceFixture();
        await Register(fixture, "student", "ana@recipehub.local");

        await ThrowsAsync<InvalidCredentialsException>(
            () => fixture.Auth.LoginAsync("student", "WrongPass1!"),
            "Invalid credentials.");
    }

    [Fact]
    public async Task LoginRejectsABlockedUser()
    {
        using var fixture = new ServiceFixture();
        await Register(fixture, "student", "ana@recipehub.local");
        var user = fixture.Context.Users.Single();
        user.SetBlocked(true);
        fixture.Context.SaveChanges();

        await ThrowsAsync<InvalidCredentialsException>(
            () => fixture.Auth.LoginAsync("student", "Password1!"),
            "User is blocked.");
    }

    [Fact]
    public async Task LoginReturnsTheUserAndStoresAVerifiableHash()
    {
        using var fixture = new ServiceFixture();
        await Register(fixture, "student", "ana@recipehub.local");

        var userDto = await fixture.Auth.LoginAsync(" STUDENT ", "Password1!");
        var account = fixture.Context.Accounts.Single();

        Assert.True(userDto.Id > 0);
        Assert.Equal("Ana Silva", userDto.FullName);
        Assert.Equal("student", userDto.Username);
        Assert.True(fixture.Passwords.VerifyPassword(account, "Password1!"));
    }

    [Fact]
    public async Task RegisterPersistsAUserWithAPasswordHash()
    {
        using var fixture = new ServiceFixture();
        var created = await Register(fixture, "student", "ana@recipehub.local");
        var account = fixture.Context.Accounts.Single();

        Assert.True(created.Id > 0);
        Assert.Equal(1, fixture.Context.Users.Count());
        Assert.True(fixture.Passwords.VerifyPassword(account, "Password1!"));
    }

    [Fact]
    public async Task RegisterRejectsADuplicateUsername()
    {
        using var fixture = new ServiceFixture();
        await Register(fixture, "student", "ana@recipehub.local");

        await ThrowsAsync<ServiceException>(
            () => Register(fixture, " STUDENT ", "other@recipehub.local"),
            "Username is already in use.");
    }

    [Fact]
    public async Task RegisterRejectsADuplicateEmail()
    {
        using var fixture = new ServiceFixture();
        await Register(fixture, "student", "ana@recipehub.local");

        await ThrowsAsync<ServiceException>(
            () => Register(fixture, "other", " Ana@RecipeHub.Local "),
            "Email is already in use.");
    }

    [Fact]
    public async Task ListingUsersRequiresAnAdministrator()
    {
        using var fixture = new ServiceFixture();
        var user = fixture.AddUser("ana");
        fixture.SignIn(user, admin: false);

        await ThrowsAsync<ServiceForbiddenException>(
            () => fixture.Users.GetAllAsync(),
            "Administrator access is required.");
    }

    [Fact]
    public async Task AnAdministratorCannotChangeTheirOwnAccess()
    {
        using var fixture = new ServiceFixture();
        var admin = fixture.AddUser("admin", AppRoles.Admin);
        fixture.SignIn(admin, admin: true);

        await ThrowsAsync<ServiceException>(
            () => fixture.Users.SetBlockedAsync(admin.Id, new BlockUserDto { IsBlocked = true }),
            "You cannot change your own access.");
        await ThrowsAsync<ServiceException>(
            () => fixture.Users.ChangeRoleAsync(admin.Id, new ChangeRoleDto { Role = AppRoles.User }),
            "You cannot change your own access.");
    }

    [Fact]
    public async Task AnAdministratorCanDeleteAnotherUserAccount()
    {
        using var fixture = new ServiceFixture();
        var admin = fixture.AddUser("admin", AppRoles.Admin);
        var member = fixture.AddUser("member");
        var category = fixture.AddCategory();
        var recipe = fixture.AddRecipe("Caldo verde", member, category, Status.Approved, admin);
        fixture.SignIn(member, admin: false);
        await fixture.Comments.CreateAsync(recipe.Id, new CommentWriteDto { Text = "Muito bom." });
        fixture.SignIn(admin, admin: true);

        await fixture.Users.DeleteAsync(member.Id);

        Assert.Equal(1, fixture.Context.Users.Count());
        Assert.Equal(0, fixture.Context.Recipes.Count());
        Assert.Equal(0, fixture.Context.Accounts.Count(account => account.UserId == member.Id));
    }

    [Fact]
    public async Task AnAdministratorCannotDeleteTheirOwnAccount()
    {
        using var fixture = new ServiceFixture();
        var admin = fixture.AddUser("admin", AppRoles.Admin);
        fixture.SignIn(admin, admin: true);

        await ThrowsAsync<ServiceException>(
            () => fixture.Users.DeleteAsync(admin.Id),
            "You cannot change your own access.");
    }

    [Fact]
    public async Task ChangingARoleRejectsAnInvalidRole()
    {
        using var fixture = new ServiceFixture();
        var admin = fixture.AddUser("admin", AppRoles.Admin);
        var member = fixture.AddUser("member");
        fixture.SignIn(admin, admin: true);

        await ThrowsAsync<InvalidAccountException>(
            () => fixture.Users.ChangeRoleAsync(member.Id, new ChangeRoleDto { Role = "Guest" }),
            "Role is invalid.");
    }

    [Fact]
    public async Task ListingEveryRecipeRequiresAnAdministrator()
    {
        using var fixture = new ServiceFixture();
        var user = fixture.AddUser("ana");
        fixture.SignIn(user, admin: false);

        await ThrowsAsync<ServiceForbiddenException>(
            () => fixture.Recipes.GetAllAsync(),
            "Administrator access is required.");
    }

    [Fact]
    public async Task AnAdministratorCanListEveryRecipe()
    {
        using var fixture = new ServiceFixture();
        var author = fixture.AddUser("ana");
        var admin = fixture.AddUser("admin", AppRoles.Admin);
        var category = fixture.AddCategory();
        fixture.AddRecipe("Caldo verde", author, category, Status.Approved, admin);
        fixture.AddRecipe("Bolo de banana", author, category, Status.Draft, admin);
        fixture.SignIn(admin, admin: true);

        var recipes = await fixture.Recipes.GetAllAsync();

        Assert.Equal(2, recipes.Count);
    }

    [Fact]
    public async Task AnonymousSearchReturnsOnlyApprovedRecipes()
    {
        using var fixture = new ServiceFixture();
        var author = fixture.AddUser("ana");
        var admin = fixture.AddUser("admin", AppRoles.Admin);
        var category = fixture.AddCategory();
        fixture.AddRecipe("Caldo verde", author, category, Status.Approved, admin);
        fixture.AddRecipe("Bolo de banana", author, category, Status.Draft, admin);
        fixture.AddRecipe("Arroz de marisco", author, category, Status.Pending, admin);

        var recipes = await fixture.Recipes.SearchAsync(new RecipeSearchDto());

        var recipe = Assert.Single(recipes);
        Assert.Equal("Caldo verde", recipe.Title);
    }

    [Fact]
    public async Task SearchingOwnRecipesRequiresAuthentication()
    {
        using var fixture = new ServiceFixture();

        await ThrowsAsync<InvalidCredentialsException>(
            () => fixture.Recipes.SearchAsync(new RecipeSearchDto { Mine = true }),
            "Authentication is required.");
    }

    [Fact]
    public async Task SearchRejectsAnInvalidDifficulty()
    {
        using var fixture = new ServiceFixture();

        await ThrowsAsync<ServiceException>(
            () => fixture.Recipes.SearchAsync(new RecipeSearchDto { Difficulty = (Difficulty)99 }),
            "Difficulty is invalid.");
    }

    [Fact]
    public async Task SearchRejectsANonPositiveMaxDuration()
    {
        using var fixture = new ServiceFixture();

        await ThrowsAsync<ServiceException>(
            () => fixture.Recipes.SearchAsync(new RecipeSearchDto { MaxDuration = 0 }),
            "Max duration must be greater than zero.");
    }

    [Fact]
    public async Task CreatingARecipeRequiresACategory()
    {
        using var fixture = new ServiceFixture();
        var author = fixture.AddUser("ana");
        fixture.SignIn(author, admin: false);
        var request = RecipeRequest(categoryId: 1);
        request.CategoryIds = [];

        await ThrowsAsync<ServiceException>(
            () => fixture.Recipes.CreateAsync(request),
            "A recipe needs at least one category.");
    }

    [Fact]
    public async Task AUserCannotManageAnotherUsersRecipe()
    {
        using var fixture = new ServiceFixture();
        var author = fixture.AddUser("ana");
        var other = fixture.AddUser("rui");
        var category = fixture.AddCategory();
        var recipe = fixture.AddRecipe("Caldo verde", author, category, Status.Draft, reviewer: null);
        fixture.SignIn(other, admin: false);

        await ThrowsAsync<ServiceForbiddenException>(
            () => fixture.Recipes.UpdateAsync(recipe.Id, RecipeRequest(category.Id)),
            "You can only manage your own recipes.");
    }

    [Fact]
    public async Task BlockedUsersCannotChangeRecipes()
    {
        using var fixture = new ServiceFixture();
        var author = fixture.AddUser("ana", blocked: true);
        fixture.SignIn(author, admin: false);

        await ThrowsAsync<ServiceForbiddenException>(
            () => fixture.Recipes.CreateAsync(RecipeRequest(1)),
            "Blocked users cannot change recipes.");
    }

    [Fact]
    public async Task ApprovingOrRejectingARecipeRequiresAnAdministrator()
    {
        using var fixture = new ServiceFixture();
        var author = fixture.AddUser("ana");
        var category = fixture.AddCategory();
        var recipe = fixture.AddRecipe("Caldo verde", author, category, Status.Pending, reviewer: null);
        fixture.SignIn(author, admin: false);

        await ThrowsAsync<ServiceForbiddenException>(
            () => fixture.Recipes.ApproveAsync(recipe.Id),
            "Administrator access is required.");
        await ThrowsAsync<ServiceForbiddenException>(
            () => fixture.Recipes.RejectAsync(recipe.Id, new RejectRecipeDto { Reason = "Incompleta" }),
            "Administrator access is required.");
    }

    [Fact]
    public async Task CreatingACategoryRequiresAnAdministrator()
    {
        using var fixture = new ServiceFixture();
        var user = fixture.AddUser("ana");
        fixture.SignIn(user, admin: false);

        await ThrowsAsync<ServiceForbiddenException>(
            () => fixture.Categories.CreateAsync(new CategoryWriteDto { Title = "Sopas" }),
            "Administrator access is required.");
    }

    [Fact]
    public async Task CategoryTitleMustBeUnique()
    {
        using var fixture = new ServiceFixture();
        var admin = fixture.AddUser("admin", AppRoles.Admin);
        fixture.SignIn(admin, admin: true);
        await fixture.Categories.CreateAsync(new CategoryWriteDto { Title = "Sopas" });

        await ThrowsAsync<ServiceException>(
            () => fixture.Categories.CreateAsync(new CategoryWriteDto { Title = " Sopas " }),
            "Category title is already in use.");
    }

    [Fact]
    public async Task ACategoryUsedByRecipesCannotBeDeleted()
    {
        using var fixture = new ServiceFixture();
        var author = fixture.AddUser("ana");
        var admin = fixture.AddUser("admin", AppRoles.Admin);
        var category = fixture.AddCategory();
        fixture.AddRecipe("Caldo verde", author, category, Status.Draft, reviewer: null);
        fixture.SignIn(admin, admin: true);

        await ThrowsAsync<ServiceException>(
            () => fixture.Categories.DeleteAsync(category.Id),
            "Category is used by recipes.");
    }

    [Fact]
    public async Task BlockedUsersCannotComment()
    {
        using var fixture = new ServiceFixture();
        var author = fixture.AddUser("ana");
        var admin = fixture.AddUser("admin", AppRoles.Admin);
        var blocked = fixture.AddUser("rui", blocked: true);
        var category = fixture.AddCategory();
        var recipe = fixture.AddRecipe("Caldo verde", author, category, Status.Approved, admin);
        fixture.SignIn(blocked, admin: false);

        await ThrowsAsync<ServiceForbiddenException>(
            () => fixture.Comments.CreateAsync(recipe.Id, new CommentWriteDto { Text = "Bom." }),
            "Blocked users cannot comment.");
    }

    [Fact]
    public async Task OnlyTheAuthorOrAnAdministratorCanDeleteAComment()
    {
        using var fixture = new ServiceFixture();
        var author = fixture.AddUser("ana");
        var admin = fixture.AddUser("admin", AppRoles.Admin);
        var commenter = fixture.AddUser("rui");
        var other = fixture.AddUser("ines");
        var category = fixture.AddCategory();
        var recipe = fixture.AddRecipe("Caldo verde", author, category, Status.Approved, admin);
        fixture.SignIn(commenter, admin: false);
        var comment = await fixture.Comments.CreateAsync(recipe.Id, new CommentWriteDto { Text = "Bom." });

        fixture.SignIn(other, admin: false);
        await ThrowsAsync<ServiceForbiddenException>(
            () => fixture.Comments.DeleteAsync(recipe.Id, comment.Id),
            "You can only delete your own comments.");

        fixture.SignIn(admin, admin: true);
        await fixture.Comments.DeleteAsync(recipe.Id, comment.Id);
        Assert.Equal(0, fixture.Context.Comments.Count());
    }

    [Fact]
    public async Task RatingRequiresAuthentication()
    {
        using var fixture = new ServiceFixture();

        await ThrowsAsync<InvalidCredentialsException>(
            () => fixture.Ratings.RateAsync(1, new RatingWriteDto { Value = 5 }),
            "Authentication is required.");
    }

    [Fact]
    public async Task RatingAMissingRecipeIsRejected()
    {
        using var fixture = new ServiceFixture();
        var user = fixture.AddUser("ana");
        fixture.SignIn(user, admin: false);

        await ThrowsAsync<ServiceNotFoundException>(
            () => fixture.Ratings.RateAsync(999, new RatingWriteDto { Value = 5 }),
            "Recipe was not found.");
    }

    [Fact]
    public async Task FavoritesRequireAuthentication()
    {
        using var fixture = new ServiceFixture();

        await ThrowsAsync<InvalidCredentialsException>(
            () => fixture.Favorites.AddAsync(1),
            "Authentication is required.");
        await ThrowsAsync<InvalidCredentialsException>(
            () => fixture.Favorites.RemoveAsync(1),
            "Authentication is required.");
    }

    [Fact]
    public async Task FavoritingAMissingRecipeIsRejected()
    {
        using var fixture = new ServiceFixture();
        var user = fixture.AddUser("ana");
        fixture.SignIn(user, admin: false);

        await ThrowsAsync<ServiceNotFoundException>(
            () => fixture.Favorites.AddAsync(999),
            "Recipe was not found.");
    }

    private static Task<UserReadDto> Register(ServiceFixture fixture, string username, string email)
    {
        return fixture.Users.RegisterAsync(new RegisterUserDto
        {
            Name = "Ana Silva",
            Email = email,
            Username = username,
            Password = "Password1!"
        });
    }

    private static RecipeWriteDto RecipeRequest(int categoryId)
    {
        return new RecipeWriteDto
        {
            Title = "Caldo verde",
            Description = "Sopa tradicional.",
            Instructions = "Coza a batata.",
            DurationInMinutes = 40,
            Difficulty = Difficulty.Easy,
            CategoryIds = [categoryId],
            Ingredients = [new IngredientDto { Title = "Couve", Quantity = 100, Unit = IngredientUnit.Grams }],
            Steps = [new StepDto { Title = "Cozer", Description = "Coza a batata.", Order = 1 }]
        };
    }

    private static async Task ThrowsAsync<TException>(Func<Task> action, string expectedMessage) where TException : Exception
    {
        var exception = await Assert.ThrowsAsync<TException>(action);
        Assert.IsType<TException>(exception);
        Assert.Equal(expectedMessage, exception.Message);
    }
}
