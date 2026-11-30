using Rumos.RecipeHub.Domain.Constants;
using Rumos.RecipeHub.Domain.Model;
using Rumos.RecipeHub.Domain.Model.Enums;

namespace Rumos.RecipeHub.Data;

public static class MemoryDomainSeeder
{
    public const string Password = "Password123!";

    public static MemorySeedData CreateSeedData()
    {
        var seedData = new MemorySeedData();
        var admin = AddUser(seedData, "Admin User", "admin@recipehub.local", "admin", AppRoles.Admin);
        var sofia = AddUser(seedData, "Sofia Martins", "sofia@recipehub.local", "sofia", AppRoles.Admin);
        var ana = AddUser(seedData, "Ana Silva", "ana@recipehub.local", "ana", AppRoles.User);
        var pedro = AddUser(seedData, "Pedro Costa", "pedro@recipehub.local", "pedro", AppRoles.User);
        var rui = AddUser(seedData, "Rui Ferreira", "rui@recipehub.local", "rui", AppRoles.User);
        var ines = AddUser(seedData, "Ines Almeida", "ines@recipehub.local", "ines", AppRoles.User);
        var tiago = AddUser(seedData, "Tiago Sousa", "tiago@recipehub.local", "tiago", AppRoles.User);
        var beatriz = AddUser(seedData, "Beatriz Lopes", "beatriz@recipehub.local", "beatriz", AppRoles.User);
        var miguel = AddUser(seedData, "Miguel Rocha", "miguel@recipehub.local", "miguel", AppRoles.User);
        var carla = AddUser(seedData, "Carla Nunes", "carla@recipehub.local", "carla", AppRoles.User);
        carla.SetBlocked(true);

        var entradas = AddCategory(seedData, "Entradas");
        var pratos = AddCategory(seedData, "Pratos principais");
        var sobremesas = AddCategory(seedData, "Sobremesas");
        var bebidas = AddCategory(seedData, "Bebidas");
        var vegetariano = AddCategory(seedData, "Vegetariano");

        var caldoVerde = CreateRecipe(
            ana,
            "Caldo verde",
            "Sopa tradicional portuguesa de couve e batata.",
            "Sirva bem quente, com um fio de azeite.",
            40,
            Difficulty.Easy,
            [entradas, vegetariano],
            [
                Ingredient.Create("Couve galega", 200, IngredientUnit.Grams),
                Ingredient.Create("Batata", 300, IngredientUnit.Grams),
                Ingredient.Create("Azeite", 30, IngredientUnit.Milliliters)
            ],
            [
                Step.Create("Cozer", "Coza a batata em agua com sal até ficar tenra.", 1),
                Step.Create("Finalizar", "Junte a couve cortada fina e deixe apurar.", 2)
            ]);
        caldoVerde.Submit();
        caldoVerde.Approve(admin);
        caldoVerde.AddComment("Ficou ótimo no jantar de domingo.", pedro);
        caldoVerde.AddComment("Usei menos azeite e funcionou bem.", rui);
        caldoVerde.AddRating(5, pedro);
        caldoVerde.AddRating(4, rui);
        caldoVerde.AddFavorite(sofia);
        caldoVerde.AddFavorite(pedro);
        seedData.Recipes.Add(caldoVerde);

        var bacalhau = CreateRecipe(
            pedro,
            "Bacalhau à Brás",
            "Bacalhau desfiado com batata palha e ovo.",
            "Misture fora do lume para o ovo ficar cremoso.",
            50,
            Difficulty.Medium,
            [pratos],
            [
                Ingredient.Create("Bacalhau demolhado", 400, IngredientUnit.Grams),
                Ingredient.Create("Batata", 500, IngredientUnit.Grams),
                Ingredient.Create("Ovos", 4, IngredientUnit.Units)
            ],
            [
                Step.Create("Preparar", "Desfie o bacalhau e frite a batata.", 1),
                Step.Create("Envolver", "Envolva com os ovos batidos e a salsa.", 2)
            ]);
        bacalhau.Submit();
        bacalhau.Approve(sofia);
        bacalhau.AddComment("A batata palha fez a diferença.", ana);
        bacalhau.AddRating(5, ana);
        bacalhau.AddFavorite(ana);
        seedData.Recipes.Add(bacalhau);

        var mousse = CreateRecipe(
            ines,
            "Mousse de chocolate",
            "Sobremesa leve de chocolate negro.",
            "Leve ao frio pelo menos duas horas.",
            20,
            Difficulty.Easy,
            [sobremesas],
            [
                Ingredient.Create("Chocolate negro", 200, IngredientUnit.Grams),
                Ingredient.Create("Natas", 200, IngredientUnit.Milliliters),
                Ingredient.Create("Ovos", 3, IngredientUnit.Units)
            ],
            [
                Step.Create("Derreter", "Derreta o chocolate em banho-maria.", 1),
                Step.Create("Arrefecer", "Dobre as natas e leve ao frio.", 2)
            ]);
        mousse.Submit();
        mousse.Approve(admin);
        mousse.AddRating(3, tiago);
        seedData.Recipes.Add(mousse);

        var arroz = CreateRecipe(
            rui,
            "Arroz de marisco",
            "Arroz caldoso com marisco fresco.",
            "Acerte o sal só no fim.",
            70,
            Difficulty.Moderate,
            [pratos],
            [
                Ingredient.Create("Arroz carolino", 300, IngredientUnit.Grams),
                Ingredient.Create("Miolo de camarão", 250, IngredientUnit.Grams),
                Ingredient.Create("Caldo de peixe", 1, IngredientUnit.Liters)
            ],
            [
                Step.Create("Refogar", "Refogue a cebola e o alho.", 1),
                Step.Create("Cozer", "Junte o arroz e o caldo quente.", 2)
            ]);
        arroz.Submit();
        seedData.Recipes.Add(arroz);

        var sumo = CreateRecipe(
            beatriz,
            "Sumo de laranja",
            "Sumo natural para o pequeno-almoço.",
            string.Empty,
            10,
            Difficulty.Easy,
            [bebidas],
            [Ingredient.Create("Laranja", 6, IngredientUnit.Units)],
            []);
        seedData.Recipes.Add(sumo);

        var bolo = CreateRecipe(
            miguel,
            "Bolo de banana",
            "Bolo húmido de banana madura.",
            "Misture a banana esmagada com os secos.",
            55,
            Difficulty.Hard,
            [sobremesas],
            [
                Ingredient.Create("Banana", 3, IngredientUnit.Units),
                Ingredient.Create("Farinha", 200, IngredientUnit.Grams),
                Ingredient.Create("Açúcar", 150, IngredientUnit.Grams)
            ],
            [Step.Create("Forno", "Leve a forno médio cerca de 40 minutos.", 1)]);
        bolo.Submit();
        bolo.Reject(admin, "A descrição de execução está incompleta.");
        seedData.Recipes.Add(bolo);

        return seedData;
    }

    private static User AddUser(
        MemorySeedData seedData,
        string name,
        string email,
        string username,
        string role)
    {
        var user = new User(name, email, username, Password, role);
        seedData.Users.Add(new SeedUser
        {
            User = user,
            Password = Password
        });
        return user;
    }

    private static Category AddCategory(MemorySeedData seedData, string title)
    {
        var category = new Category(title);
        seedData.Categories.Add(category);
        return category;
    }

    private static Recipe CreateRecipe(
        User author,
        string title,
        string description,
        string instructions,
        int durationInMinutes,
        Difficulty difficulty,
        IEnumerable<Category> categories,
        IEnumerable<Ingredient> ingredients,
        IEnumerable<Step> steps)
    {
        var recipe = new Recipe(
            title,
            description,
            instructions,
            durationInMinutes,
            difficulty,
            author,
            ingredients,
            steps,
            categories);

        author.Recipes.Add(recipe);
        return recipe;
    }
}
