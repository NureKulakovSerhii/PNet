using BackEnd.Dto.ReviewDtos;

namespace BackEnd.Services.Interfaces
{
    public interface IReviewService
    {
        Task<ReviewDto> LeaveReviewAsync(int recipeId, LeaveReviewDto dto, int userId);
    }
}
