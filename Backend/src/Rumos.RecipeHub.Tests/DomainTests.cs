using Rumos.RecipeHub.Data;
using Rumos.RecipeHub.Domain.Constants;
using Rumos.RecipeHub.Domain.Exceptions;
using Rumos.RecipeHub.Domain.Model;
using Rumos.RecipeHub.Domain.Model.Enums;
using Xunit;

namespace Rumos.RecipeHub.Tests;

public class DomainTests
{
    [Fact]
    public void StrongPasswordCreatesAccountWithoutStoringThePassword()
    {
        var account = new Account(" Student ", "Password1!", AppRoles.User);

        Assert.Equal("student", account.Username);
        Assert.Equal(string.Empty, account.PasswordHash);
        Assert.Equal(AppRoles.User, account.Role);
    }

    [Fact]
    public void PasswordIsRequired()
    {
        Throws<InvalidAccountException>(() => new Account("student", "   ", AppRoles.User), "Password is required.");
    }

    [Fact]
    public void PasswordMustHaveAtLeast8Characters()
    {
        Throws<InvalidAccountException>(() => new Account("student", "Pass1!a", AppRoles.User), "Password must have at least 8 characters.");
    }

    [Fact]
    public void PasswordMustContainACapitalLetter()
    {
        Throws<InvalidAccountException>(() => new Account("student", "password1!", AppRoles.User), "Password must contain at least one capital letter.");
    }

    [Fact]
    public void PasswordMustContainALowercaseLetter()
    {
        Throws<InvalidAccountException>(() => new Account("student", "PASSWORD1!", AppRoles.User), "Password must contain at least one lowercase letter.");
    }

    [Fact]
    public void PasswordMustContainANumber()
    {
        Throws<InvalidAccountException>(() => new Account("student", "Password!", AppRoles.User), "Password must contain at least one number.");
    }

    [Fact]
    public void PasswordMustContainASpecialCharacter()
    {
        Throws<InvalidAccountException>(() => new Account("student", "Password1", AppRoles.User), "Password must contain at least one special character.");
    }

    [Fact]
    public void UsernameIsRequired()
    {
        Throws<InvalidAccountException>(() => new Account("   ", "Password1!", AppRoles.User), "Username is required.");
    }

    [Fact]
    public void UsernameMustBeAtLeast3Characters()
    {
        Throws<InvalidAccountException>(() => new Account("ab", "Password1!", AppRoles.User), "Username must be at least 3 characters long.");
    }

    [Fact]
    public void UsernameMustBeAtMost20Characters()
    {
        Throws<InvalidAccountException>(() => new Account(new string('a', 21), "Password1!", AppRoles.User), "Username must be at most 20 characters long.");
    }

    [Fact]
    public void UsernameCannotContainSpaces()
    {
        Throws<InvalidAccountException>(() => new Account("bad name", "Password1!", AppRoles.User), "Username cannot contain spaces.");
    }

    [Fact]
    public void UsernameCanOnlyContainLettersAndNumbers()
    {
        Throws<InvalidAccountException>(() => new Account("bad_name", "Password1!", AppRoles.User), "Username can only contain letters and numbers.");
    }

    [Fact]
    public void RoleIsInvalid()
    {
        Throws<InvalidAccountException>(() => new Account("student", "Password1!", "Guest"), "Role is invalid.");
    }

    [Fact]
    public void NameIsRequired()
    {
        Throws<InvalidUserException>(() => new User("   ", "ana@recipehub.local", "ana", "Password1!", AppRoles.User), "Name is required.");
    }

    [Fact]
    public void NameMustBeAtLeast2Characters()
    {
        Throws<InvalidUserException>(() => new User(" A ", "ana@recipehub.local", "ana", "Password1!", AppRoles.User), "Name must be at least 2 characters long.");
    }

    [Fact]
    public void NameMustBeAtMost80Characters()
    {
        Throws<InvalidUserException>(() => new User(new string('a', 81), "ana@recipehub.local", "ana", "Password1!", AppRoles.User), "Name must be at most 80 characters long.");
    }

    [Fact]
    public void EmailIsRequired()
    {
        Throws<InvalidUserException>(() => new User("Ana Silva", "   ", "ana", "Password1!", AppRoles.User), "Email is required.");
    }

    [Fact]
    public void EmailIsInvalid()
    {
        Throws<InvalidUserException>(() => new User("Ana Silva", "ana@", "ana", "Password1!", AppRoles.User), "Email is invalid.");
    }

    [Fact]
    public void EmailIsNormalized()
    {
        var user = new User("Ana Silva", "  Ana@RecipeHub.Local ", "ana", "Password1!", AppRoles.User);

        Assert.Equal("ana@recipehub.local", user.Email);
        Assert.Equal("Ana Silva", user.Name);
    }

    [Fact]
    public void CategoryTitleIsRequired()
    {
        Throws<InvalidCategoryException>(() => new Category("   "), "Category title is required.");
    }

    [Fact]
    public void CategoryTitleMustBeAtMost60Characters()
    {
        Throws<InvalidCategoryException>(() => new Category(new string('a', 61)), "Category title must be at most 60 characters long.");
    }

    [Fact]
    public void CategoryTitleIsTrimmed()
    {
        Assert.Equal("Sopas", new Category("  Sopas  ").Title);
    }

    [Fact]
    public void IngredientTitleIsRequired()
    {
        Throws<InvalidRecipeException>(() => Ingredient.Create("   ", 1, IngredientUnit.Units), "Ingredient title is required.");
    }

    [Fact]
    public void IngredientTitleMustBeAtMost80Characters()
    {
        Throws<InvalidRecipeException>(() => Ingredient.Create(new string('a', 81), 1, IngredientUnit.Units), "Ingredient title must be at most 80 characters long.");
    }

    [Fact]
    public void IngredientQuantityMustBeGreaterThanZero()
    {
        Throws<InvalidRecipeException>(() => Ingredient.Create("Batata", 0, IngredientUnit.Grams), "Ingredient quantity must be greater than zero.");
    }

    [Fact]
    public void IngredientUnitIsInvalid()
    {
        Throws<InvalidRecipeException>(() => Ingredient.Create("Batata", 1, (IngredientUnit)99), "Ingredient unit is invalid.");
    }

    [Fact]
    public void StepTitleIsRequired()
    {
        Throws<InvalidRecipeException>(() => Step.Create("   ", "Coza a batata.", 1), "Step title is required.");
    }

    [Fact]
    public void StepDescriptionIsRequired()
    {
        Throws<InvalidRecipeException>(() => Step.Create("Cozer", "   ", 1), "Step description is required.");
    }

    [Fact]
    public void StepOrderMustBeGreaterThanZero()
    {
        Throws<InvalidRecipeException>(() => Step.Create("Cozer", "Coza a batata.", 0), "Step order must be greater than zero.");
    }

    [Fact]
    public void StepTitleMustBeAtMost120Characters()
    {
        Throws<InvalidRecipeException>(() => Step.Create(new string('a', 121), "Coza a batata.", 1), "Step title must be at most 120 characters long.");
    }

    [Fact]
    public void StepDescriptionMustBeAtMost2000Characters()
    {
        Throws<InvalidRecipeException>(() => Step.Create("Cozer", new string('a', 2001), 1), "Step description must be at most 2000 characters long.");
    }

    [Fact]
    public void RecipeTitleIsRequired()
    {
        Throws<InvalidRecipeException>(() => NewRecipe(title: "   "), "Title is required.");
    }

    [Fact]
    public void RecipeDescriptionIsRequired()
    {
        Throws<InvalidRecipeException>(() => NewRecipe(description: "   "), "Description is required.");
    }

    [Fact]
    public void RecipeDurationMustBeGreaterThanZero()
    {
        Throws<InvalidRecipeException>(() => NewRecipe(duration: 0), "Duration must be greater than zero.");
    }

    [Fact]
    public void RecipeDifficultyIsInvalid()
    {
        Throws<InvalidRecipeException>(() => NewRecipe(difficulty: (Difficulty)99), "Difficulty is invalid.");
    }

    [Fact]
    public void RecipeCategoriesAreRequired()
    {
        Throws<InvalidRecipeException>(() => NewRecipe(omitCategories: true), "Categories are required.");
    }

    [Fact]
    public void RecipeNeedsAtLeastOneCategory()
    {
        Throws<InvalidRecipeException>(() => NewRecipe(categories: []), "A recipe needs at least one category.");
    }

    [Fact]
    public void RecipeIngredientsAreRequired()
    {
        Throws<InvalidRecipeException>(() => NewRecipe(omitIngredients: true), "Ingredients are required.");
    }

    [Fact]
    public void StepOrderMustBeUnique()
    {
        Throws<InvalidRecipeException>(
            () => NewRecipe(steps:
            [
                Step.Create("Cozer", "Coza a batata.", 1),
                Step.Create("Temperar", "Junte o azeite.", 1)
            ]),
            "Step order must be unique.");
    }

    [Fact]
    public void OnlyDraftOrRejectedRecipesCanBeSubmitted()
    {
        var recipe = NewRecipe();
        recipe.Submit();

        Throws<InvalidRecipeException>(recipe.Submit, "Only draft or rejected recipes can be submitted.");
    }

    [Fact]
    public void SubmitRequiresAnIngredient()
    {
        Throws<InvalidRecipeException>(() => NewRecipe(ingredients: []).Submit(), "A recipe needs at least one ingredient before it can be submitted.");
    }

    [Fact]
    public void SubmitRequiresInstructions()
    {
        Throws<InvalidRecipeException>(() => NewRecipe(instructions: "   ").Submit(), "Instructions are required before a recipe can be submitted.");
    }

    [Fact]
    public void SubmitRequiresACategory()
    {
        var recipe = NewRecipe();
        recipe.Categories.Clear();

        Throws<InvalidRecipeException>(recipe.Submit, "A recipe needs at least one category before it can be submitted.");
    }

    [Fact]
    public void RejectedRecipeCanBeSubmittedAgain()
    {
        var recipe = NewRecipe();
        var admin = NewUser(role: AppRoles.Admin);
        recipe.Submit();
        recipe.Reject(admin, "Incompleta");
        recipe.Submit();

        Assert.Equal(Status.Pending, recipe.Status);
        Assert.Null(recipe.RejectionReason);
    }

    [Fact]
    public void OnlyPendingRecipesCanBeApproved()
    {
        Throws<InvalidRecipeException>(() => NewRecipe().Approve(NewUser(role: AppRoles.Admin)), "Only pending recipes can be reviewed.");
    }

    [Fact]
    public void OnlyAnAdministratorCanApproveARecipe()
    {
        var recipe = NewRecipe();
        recipe.Submit();

        Throws<InvalidRecipeException>(() => recipe.Approve(NewUser("ana")), "Only an administrator can review a recipe.");
    }

    [Fact]
    public void RejectionReasonIsRequired()
    {
        var recipe = NewRecipe();
        recipe.Submit();

        Throws<InvalidRecipeException>(() => recipe.Reject(NewUser(role: AppRoles.Admin), "   "), "Rejection reason is required.");
    }

    [Fact]
    public void RejectionReasonMustBeAtMost500Characters()
    {
        var recipe = NewRecipe();
        recipe.Submit();

        Throws<InvalidRecipeException>(
            () => recipe.Reject(NewUser(role: AppRoles.Admin), new string('a', 501)),
            "Rejection reason must be at most 500 characters long.");
    }

    [Fact]
    public void EditingAnApprovedRecipeReturnsItToPending()
    {
        var recipe = NewRecipe();
        recipe.Submit();
        recipe.Approve(NewUser(role: AppRoles.Admin));
        recipe.Edit(
            recipe.Title,
            recipe.Description,
            recipe.Instructions,
            recipe.DurationInMinutes,
            recipe.Difficulty,
            recipe.Ingredients.ToList(),
            recipe.Steps.ToList(),
            recipe.Categories.ToList());

        Assert.Equal(Status.Pending, recipe.Status);
        Assert.Null(recipe.ReviewedBy);
        Assert.Null(recipe.RejectionReason);
    }

    [Fact]
    public void OnlyApprovedRecipesCanBeRated()
    {
        Throws<InvalidRecipeException>(() => NewRecipe().AddRating(5, NewUser("pedro", username: "pedro")), "Only approved recipes can be rated.");
    }

    [Fact]
    public void RatingMustBeBetween1And5()
    {
        var recipe = ApprovedRecipe();

        Throws<InvalidRecipeException>(() => recipe.AddRating(0, NewUser("pedro", username: "pedro")), "Rating must be between 1 and 5.");
        Throws<InvalidRecipeException>(() => recipe.AddRating(6, NewUser("pedro", username: "pedro")), "Rating must be between 1 and 5.");
    }

    [Fact]
    public void BlockedUsersCannotRate()
    {
        var user = NewUser("pedro", username: "pedro");
        user.SetBlocked(true);

        Throws<InvalidRecipeException>(() => ApprovedRecipe().AddRating(5, user), "Blocked users cannot change recipe content.");
    }

    [Fact]
    public void ASecondRatingFromTheSameUserUpdatesTheValue()
    {
        var recipe = ApprovedRecipe();
        var user = NewUser("pedro", username: "pedro");
        user.Id = 4;
        recipe.AddRating(5, user);

        var sameUser = NewUser("Pedro Costa", "pedro@recipehub.local", "pedro2");
        sameUser.Id = 4;
        recipe.AddRating(2, sameUser);

        var rating = Assert.Single(recipe.Ratings);
        Assert.Equal(2, rating.Value);
    }

    [Fact]
    public void OnlyApprovedRecipesCanBeAddedToFavorites()
    {
        Throws<InvalidRecipeException>(() => NewRecipe().AddFavorite(NewUser("pedro", username: "pedro")), "Only approved recipes can be added to favorites.");
    }

    [Fact]
    public void RecipeCannotBeFavoritedTwice()
    {
        var recipe = ApprovedRecipe();
        var user = NewUser("pedro", username: "pedro");
        recipe.AddFavorite(user);

        Throws<InvalidRecipeException>(() => recipe.AddFavorite(user), "Recipe is already a favorite.");
    }

    [Fact]
    public void RemovingAMissingFavoriteIsRejected()
    {
        Throws<InvalidRecipeException>(() => ApprovedRecipe().RemoveFavorite(NewUser("pedro", username: "pedro")), "Recipe is not a favorite.");
    }

    [Fact]
    public void OnlyApprovedRecipesCanReceiveComments()
    {
        Throws<InvalidRecipeException>(() => NewRecipe().AddComment("Bom.", NewUser("pedro", username: "pedro")), "Only approved recipes can receive comments.");
    }

    [Fact]
    public void CommentTextIsRequired()
    {
        Throws<InvalidRecipeException>(() => ApprovedRecipe().AddComment("   ", NewUser("pedro", username: "pedro")), "Comment text is required.");
    }

    [Fact]
    public void CommentTextMustBeAtMost1000Characters()
    {
        Throws<InvalidRecipeException>(
            () => ApprovedRecipe().AddComment(new string('a', 1001), NewUser("pedro", username: "pedro")),
            "Comment text must be at most 1000 characters long.");
    }

    [Fact]
    public void BlockedUsersCannotComment()
    {
        var user = NewUser("pedro", username: "pedro");
        user.SetBlocked(true);

        Throws<InvalidRecipeException>(() => ApprovedRecipe().AddComment("Bom.", user), "Blocked users cannot change recipe content.");
    }

    [Fact]
    public void MemorySeedDoesNotStorePasswords()
    {
        var seedData = MemoryDomainSeeder.CreateSeedData();

        Assert.True(seedData.Users.Count >= 5);

        foreach (var entry in seedData.Users)
        {
            Assert.Equal(string.Empty, entry.User.Account.PasswordHash);
        }
    }

    private static User NewUser(string name = "Ana Silva", string email = "ana@recipehub.local", string username = "ana", string role = AppRoles.User)
    {
        return new User(name, email, username, "Password1!", role);
    }

    private static Recipe NewRecipe(
        string title = "Caldo verde",
        string description = "Sopa tradicional.",
        string instructions = "Coza a batata.",
        int duration = 40,
        Difficulty difficulty = Difficulty.Easy,
        User? author = null,
        IEnumerable<Ingredient>? ingredients = null,
        bool omitIngredients = false,
        IEnumerable<Step>? steps = null,
        IEnumerable<Category>? categories = null,
        bool omitCategories = false)
    {
        IEnumerable<Ingredient>? ingredientList = omitIngredients
            ? null
            : ingredients ?? [Ingredient.Create("Couve", 100, IngredientUnit.Grams)];
        var stepList = steps ?? [Step.Create("Cozer", "Coza a batata.", 1)];
        IEnumerable<Category>? categoryList = omitCategories
            ? null
            : categories ?? [new Category("Sopas")];

        return new Recipe(
            title,
            description,
            instructions,
            duration,
            difficulty,
            author ?? NewUser(),
            ingredientList!,
            stepList,
            categoryList!);
    }

    private static Recipe ApprovedRecipe()
    {
        var recipe = NewRecipe();
        recipe.Submit();
        recipe.Approve(NewUser("Admin User", "admin@recipehub.local", "admin", AppRoles.Admin));
        return recipe;
    }

    private static void Throws<TException>(Action action, string expectedMessage) where TException : Exception
    {
        var exception = Assert.Throws<TException>(action);
        Assert.IsType<TException>(exception);
        Assert.Equal(expectedMessage, exception.Message);
    }
}
