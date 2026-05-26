namespace BackEnd.Dto.RecipeDto
{
    public class SaveRecipeDto
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string Instructions { get; set; }
        public int CookingTime { get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public List<RecipeIngredientDto> Ingredients { get; set; } = new();
    }
}
