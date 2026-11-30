using Rumos.RecipeHub.Domain.Interfaces;

namespace Rumos.RecipeHub.Domain.Model.Common;

public abstract class Entity : IEntity
{
    public int Id { get; set; }
}
