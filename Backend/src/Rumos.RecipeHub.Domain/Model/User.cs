using Rumos.RecipeHub.Domain.Exceptions;
using Rumos.RecipeHub.Domain.Model.Common;

namespace Rumos.RecipeHub.Domain.Model;

public class User : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsBlocked { get; set; }
    public Account Account { get; set; } = null!;
    public List<Recipe> Recipes { get; set; } = [];
    public List<Comment> Comments { get; set; } = [];
    public List<Favorite> Favorites { get; set; } = [];
    public List<Rating> Ratings { get; set; } = [];
    public List<Recipe> ReviewedRecipes { get; set; } = [];

    private User()
    {
    }

    public User(string name, string email, string username, string password, string role) : this()
    {
        ChangeName(name);
        ChangeEmail(email);
        Account = new Account(username, password, role);
    }

    public void ChangeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidUserException("Name is required.");
        }

        var normalizedName = name.Trim();

        if (normalizedName.Length < 2)
        {
            throw new InvalidUserException("Name must be at least 2 characters long.");
        }

        if (normalizedName.Length > 80)
        {
            throw new InvalidUserException("Name must be at most 80 characters long.");
        }

        Name = normalizedName;
    }

    public void ChangeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidUserException("Email is required.");
        }

        var normalizedEmail = email.Trim().ToLower();

        if (normalizedEmail.Length > 120 || !IsValidEmail(normalizedEmail))
        {
            throw new InvalidUserException("Email is invalid.");
        }

        Email = normalizedEmail;
    }

    public void SetBlocked(bool isBlocked)
    {
        IsBlocked = isBlocked;
    }

    private static bool IsValidEmail(string email)
    {
        var atIndex = email.IndexOf('@');

        if (atIndex <= 0 || atIndex != email.LastIndexOf('@'))
        {
            return false;
        }

        var domain = email[(atIndex + 1)..];
        return domain.Contains('.') && !domain.StartsWith('.') && !domain.EndsWith('.');
    }
}
