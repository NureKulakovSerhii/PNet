using System.ComponentModel.DataAnnotations.Schema;

namespace BackEnd.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string Instructions { get; set; }
        public int CookingTime { get; set; } // in minutes
        [Column(TypeName = "decimal(18,2)")]
        public decimal AverageRating { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public int AuthorId { get; set; }
        public User Author { get; set; }
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<ReciepeIngridientMap> RecipeIngredients { get; set; } = new List<ReciepeIngridientMap>();

        public int CalculateTotalCallories()
        {
            if (RecipeIngredients == null || !RecipeIngredients.Any())
                return 0;
            decimal total = RecipeIngredients.Where(ri => ri.Ingredient != null).Sum(ri => ri.Amount / 100m * ri.Ingredient.CaloriesPer100g);
            return (int)Math.Round(total);
        }
    }
}   
