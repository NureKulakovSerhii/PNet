namespace BackEnd.Dto.RecipeDto
{
    public class IngredientDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int CaloriesPer100g { get; set; }
    }
}
