using BackEnd.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackEnd.Data.Configurations
{
    public class ReciepeIngredientMapConfiguration : IEntityTypeConfiguration<ReciepeIngridientMap>
    {
        public void Configure(EntityTypeBuilder<ReciepeIngridientMap> builder)
        {
            builder.ToTable("RecipeIngredientMap");

            builder.HasKey(rim => new { rim.RecipeId, rim.IngredientId });

            builder.Property(rim => rim.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasOne(rim => rim.Recipe)
                .WithMany(r => r.RecipeIngredients)
                .HasForeignKey(rim => rim.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(rim => rim.Ingredient)
                .WithMany(i => i.RecipeIngredients)
                .HasForeignKey(rim => rim.IngredientId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
