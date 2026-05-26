using BackEnd.Models;

namespace BackEnd.Data.Repositories.Interfaces
{
    public interface IRecipeRepository
    {
        Task<IEnumerable<Recipe>>GetRecipesAsync();
        Task<Recipe?> GetRecipeByIdAsync(int id);
        Task<Recipe> CreateRecipeAsync(Recipe recipe);
        Task<Recipe> UpdateRecipeAsync(Recipe recipe);
        Task<bool> DeleteRecipeAsync(int id);
        Task<List<Ingredient>> GetIngredientsAsync(string? search = null);
        Task<List<Category>> GetCategoriesAsync();
    }
}
