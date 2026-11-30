using Rumos.RecipeHub.Domain.Model;
using Rumos.RecipeHub.Domain.Model.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Rumos.RecipeHub.Data.Configurations;

internal sealed class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("Ingredients");
        builder.HasKey(ingredient => ingredient.Id);

        builder.Property(ingredient => ingredient.Title)
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(ingredient => ingredient.Quantity)
            .IsRequired();

        builder.Property(ingredient => ingredient.Unit)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne(ingredient => ingredient.Recipe)
            .WithMany(recipe => recipe.Ingredients)
            .HasForeignKey(ingredient => ingredient.RecipeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
