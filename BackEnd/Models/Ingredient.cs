using BackEnd.Enums;

namespace BackEnd.Models
{
    public class Ingredient
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int CaloriesPer100g { get; set; }
        public Unit Unit { get; set; }
        public ICollection<ReciepeIngridientMap> RecipeIngredients { get; set; } = new List<ReciepeIngridientMap>();
    }
}
