using BackEnd.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackEnd.Data.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews", t =>
            {
                t.HasCheckConstraint("CK_ReviewRating", "[Rating] >= 1 AND [Rating] <= 5");
                t.HasTrigger("UpdateRating");
            });
            builder.HasKey(r => r.Id);
            builder.Property(r => r.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(r => r.Recipe)
                .WithMany(re => re.Reviews)
                .HasForeignKey(r => r.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.User)
                .WithMany(u => u.UserReviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
