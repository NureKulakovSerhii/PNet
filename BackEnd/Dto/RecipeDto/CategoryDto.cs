namespace BackEnd.Dto.RecipeDto
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public required string CategoryName { get; set; }
        public string? ImageUrl { get; set; }
    }
}
