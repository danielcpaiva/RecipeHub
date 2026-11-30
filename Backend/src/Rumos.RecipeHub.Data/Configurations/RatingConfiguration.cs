using Rumos.RecipeHub.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Rumos.RecipeHub.Data.Configurations;

internal sealed class RatingConfiguration : IEntityTypeConfiguration<Rating>
{
    public void Configure(EntityTypeBuilder<Rating> builder)
    {
        builder.ToTable("Ratings");
        builder.HasKey(rating => rating.Id);

        builder.Property(rating => rating.Value)
            .IsRequired();

        builder.HasIndex(rating => new { rating.UserId, rating.RecipeId })
            .IsUnique();

        builder.HasOne(rating => rating.Recipe)
            .WithMany(recipe => recipe.Ratings)
            .HasForeignKey(rating => rating.RecipeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rating => rating.User)
            .WithMany(user => user.Ratings)
            .HasForeignKey(rating => rating.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
