using BackEnd.Dto.RecipeDto;
using BackEnd.Models;

namespace BackEnd.Services.Interfaces
{
    public interface IRecipeService
    {
        Task<IEnumerable<RecipeDto>> GetAllRecipesAsync(string? search = null, int? categoryId = null);
        Task<RecipeDetailDto?> GetRecipeByIdAsync(int id);
        Task<RecipeDetailDto> CreateRecipeAsync(SaveRecipeDto dto, int authorId);
        Task<RecipeDetailDto> UpdateRecipeAsync(int id, SaveRecipeDto dto, int currentUserId);
        Task<bool> DeleteRecipeAsync(int id, int currentUserId, string currentUserRole);
        Task<List<IngredientDto>> GetIngredientsAsync(string? search = null);
        Task<List<CategoryDto>> GetCategoriesAsync();
    }
}
