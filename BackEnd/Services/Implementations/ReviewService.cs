using AutoMapper;
using BackEnd.Data.Repositories.Interfaces;
using BackEnd.Models;
using BackEnd.Services.Interfaces;
using BackEnd.Dto.ReviewDtos;

namespace BackEnd.Services.Implementations
{
    public class ReviewService(IRecipeRepository recipeRepository, IReviewRepository reviewRepository, IMapper mapper) : IReviewService
    {
        public async Task<ReviewDto> LeaveReviewAsync(int recipeId, LeaveReviewDto dto, int userId)
        {
            var recipe = await recipeRepository.GetRecipeByIdAsync(recipeId);
            if (recipe == null)
                throw new KeyNotFoundException("Recipe not found");
            var alreadyReviewed = await reviewRepository.HasUserReviewedRecipeAsync(recipeId, userId);
            if (alreadyReviewed)
                throw new InvalidOperationException("You have alredy left review on this recipe");
            var review = mapper.Map<Review>(dto);
            review.RecipeId = recipeId;
            review.UserId = userId;
            await reviewRepository.AddReviewAsync(review);
            return mapper.Map<ReviewDto>(review);
        }
    }
}
