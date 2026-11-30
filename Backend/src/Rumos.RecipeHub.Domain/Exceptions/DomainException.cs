namespace Rumos.RecipeHub.Domain.Exceptions;

public class DomainException(string message) : Exception(message);

public class InvalidUserException(string message) : DomainException(message);

public class InvalidAccountException(string message) : DomainException(message);

public class InvalidRecipeException(string message) : DomainException(message);

public class InvalidCategoryException(string message) : DomainException(message);
