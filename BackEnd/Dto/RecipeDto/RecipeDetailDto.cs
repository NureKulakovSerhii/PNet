using BackEnd.Dto.ReviewDtos;

namespace BackEnd.Dto.RecipeDto
{
    public class RecipeDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Instructions { get; set; }
        public string CategoryName { get; set; }
        public string AuthorName { get; set; }
        public int CookingTime { get; set; }
        public decimal AverageRating { get; set; }
        public string? ImageUrl { get; set; }
        public int TotalCalories { get; set; }
        public List<IngredientLineDto> Ingredients { get; set; } = new();
        public List<ReviewDto> Reviews { get; set; } = new();
    }
}
