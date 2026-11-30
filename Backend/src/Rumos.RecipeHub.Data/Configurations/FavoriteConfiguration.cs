using Rumos.RecipeHub.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Rumos.RecipeHub.Data.Configurations;

internal sealed class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> builder)
    {
        builder.ToTable("Favorites");
        builder.HasKey(favorite => favorite.Id);

        builder.HasIndex(favorite => new { favorite.UserId, favorite.RecipeId })
            .IsUnique();

        builder.HasOne(favorite => favorite.Recipe)
            .WithMany(recipe => recipe.Favorites)
            .HasForeignKey(favorite => favorite.RecipeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(favorite => favorite.User)
            .WithMany(user => user.Favorites)
            .HasForeignKey(favorite => favorite.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
