using BackEnd.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackEnd.Data.Configurations
{
    public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
    {
        public void Configure(EntityTypeBuilder<Recipe> builder)
        {
            builder.ToTable("Recipes");
            builder.ToTable("Recipes", t =>
            {
                t.HasTrigger("LogDeletedRecipes");
            });
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Title)
                .IsRequired()
                .HasMaxLength(150);
            builder.Property(r => r.AverageRating)
                .HasColumnType("decimal(3,2)")
                .HasDefaultValue(0.00m);
            builder.Property(r => r.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            builder.HasOne(r => r.Author)
                .WithMany(u => u.UserRecipes)
                .HasForeignKey(r => r.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
