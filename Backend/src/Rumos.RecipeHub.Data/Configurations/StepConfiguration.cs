using Rumos.RecipeHub.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Rumos.RecipeHub.Data.Configurations;

internal sealed class StepConfiguration : IEntityTypeConfiguration<Step>
{
    public void Configure(EntityTypeBuilder<Step> builder)
    {
        builder.ToTable("Steps");
        builder.HasKey(step => step.Id);

        builder.Property(step => step.Title)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(step => step.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(step => step.Order)
            .HasColumnName("StepOrder")
            .IsRequired();

        builder.HasOne(step => step.Recipe)
            .WithMany(recipe => recipe.Steps)
            .HasForeignKey(step => step.RecipeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
