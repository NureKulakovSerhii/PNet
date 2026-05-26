using BackEnd.Data.Repositories.Interfaces;
using BackEnd.Models;
using Microsoft.EntityFrameworkCore;

namespace BackEnd.Data.Repositories.Implemantations
{
    public class RecipeRepository(AppDbContext appDbContext) : IRecipeRepository
    {
        public async Task<Recipe> CreateRecipeAsync(Recipe recipe)
        {
            appDbContext.Recipes.Add(recipe);
            await appDbContext.SaveChangesAsync();
            return recipe;
        }

        public async Task<bool> DeleteRecipeAsync(int id)
        {
            var recipe = await appDbContext.Recipes.FindAsync(id);
            if (recipe == null)
                return false;
            appDbContext.Recipes.Remove(recipe);
            await appDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await appDbContext.Categories.ToListAsync();
        }

        public async Task<List<Ingredient>> GetIngredientsAsync(string? search = null)
        {
            var query = appDbContext.Ingredients.AsQueryable();
            if(!string.IsNullOrEmpty(search))
            {
                query = query.Where(i => i.Name.Contains(search));
            }
            return await query.ToListAsync();
        }

        public async Task<Recipe?> GetRecipeByIdAsync(int id)
        {
            var recipe = await appDbContext.Recipes.Include(r => r.Category)
                .Include(r => r.Author)
                .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
                .FirstOrDefaultAsync(r => r.Id == id);
            return recipe;
        }

        public async Task<IEnumerable<Recipe>> GetRecipesAsync()
        {
            var recipes = await appDbContext.Recipes.Include(r => r.Category)
                .Include(r => r.Author)
                .Include(r => r.RecipeIngredients)
                .ThenInclude(ri => ri.Ingredient)
                .ToListAsync();
            return recipes;
        }

        public async Task<Recipe> UpdateRecipeAsync(Recipe recipe)
        {
            appDbContext.Recipes.Update(recipe);
            await appDbContext.SaveChangesAsync();
            return recipe;
        }
    }
}
