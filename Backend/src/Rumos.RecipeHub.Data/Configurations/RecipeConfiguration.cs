using Rumos.RecipeHub.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Rumos.RecipeHub.Data.Configurations;

internal sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("Recipes");
        builder.HasKey(recipe => recipe.Id);

        builder.Property(recipe => recipe.Title)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(recipe => recipe.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(recipe => recipe.Instructions)
            .HasMaxLength(8000)
            .IsRequired();

        builder.Property(recipe => recipe.DurationInMinutes)
            .IsRequired();

        builder.Property(recipe => recipe.Difficulty)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(recipe => recipe.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(recipe => recipe.RejectionReason)
            .HasMaxLength(500);

        builder.Property(recipe => recipe.CreatedAt)
            .IsRequired();

        builder.HasMany(recipe => recipe.Categories)
            .WithMany(category => category.Recipes)
            .UsingEntity(join => join.ToTable("RecipeCategories"));
    }
}
