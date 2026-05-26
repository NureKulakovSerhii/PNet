using BackEnd.Models;

namespace BackEnd.Data.Repositories.Interfaces
{
    public interface IReviewRepository
    {
        Task<Review> AddReviewAsync(Review review);
        Task<bool> HasUserReviewedRecipeAsync(int recipeId, int userId);
        Task<List<Review>> GetReviewsByRecipeIdAsync(int recipeId);
    }
}
