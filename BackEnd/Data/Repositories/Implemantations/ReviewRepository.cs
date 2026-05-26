using BackEnd.Data.Repositories.Interfaces;
using BackEnd.Models;
using Microsoft.EntityFrameworkCore;

namespace BackEnd.Data.Repositories.Implemantations
{
    public class ReviewRepository(AppDbContext appDbContext) : IReviewRepository
    {
        public async Task<Review> AddReviewAsync(Review review)
        {
            appDbContext.Reviews.Add(review);
            await appDbContext.SaveChangesAsync();
            return review;
        }

        public async Task<List<Review>> GetReviewsByRecipeIdAsync(int recipeId)
        {
            var reviews = await appDbContext.Reviews
                .Where(r => r.RecipeId == recipeId)
                .ToListAsync();
            return reviews;
        }

        public async Task<bool> HasUserReviewedRecipeAsync(int recipeId, int userId)
        {
            return await appDbContext.Reviews.AnyAsync(r => r.RecipeId == recipeId && r.UserId == userId);
        }
    }
}
