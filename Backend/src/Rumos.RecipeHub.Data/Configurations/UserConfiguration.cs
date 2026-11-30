using Rumos.RecipeHub.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Rumos.RecipeHub.Data.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(user => user.Id);

        builder.Property(user => user.Name)
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(user => user.Email)
            .HasMaxLength(120)
            .IsRequired();

        builder.HasIndex(user => user.Email)
            .IsUnique();

        builder.Property(user => user.IsBlocked)
            .IsRequired();

        builder.HasOne(user => user.Account)
            .WithOne(account => account.User)
            .HasForeignKey<Account>(account => account.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(user => user.Account)
            .IsRequired();

        builder.HasMany(user => user.Recipes)
            .WithOne(recipe => recipe.Author)
            .HasForeignKey(recipe => recipe.AuthorId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(user => user.ReviewedRecipes)
            .WithOne(recipe => recipe.ReviewedBy)
            .HasForeignKey(recipe => recipe.ReviewedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
