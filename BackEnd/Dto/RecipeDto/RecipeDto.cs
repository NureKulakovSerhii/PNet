namespace BackEnd.Dto.RecipeDto
{
    public class RecipeDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string CategoryName { get; set; }
        public string AuthorName { get; set; }
        public int CookingTime { get; set; }
        public decimal AverageRating { get; set; }
        public string? ImageUrl { get; set; }
        public int TotalCalories { get; set; }
    }
}
