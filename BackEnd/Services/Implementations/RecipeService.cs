using AutoMapper;
using BackEnd.Data.Repositories.Interfaces;
using BackEnd.Dto.RecipeDto;
using BackEnd.Dto.ReviewDtos;
using BackEnd.Models;
using BackEnd.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace BackEnd.Services.Implementations
{
    public class RecipeService(IRecipeRepository recipeRepository, IReviewRepository reviewRepository, IMapper mapper, IMemoryCache cache) : IRecipeService
    {
        public async Task<RecipeDetailDto> CreateRecipeAsync(SaveRecipeDto dto, int authorId)
        {
            ValidateRecipeData(dto);
            var recipe = mapper.Map<Recipe>(dto);
            recipe.AuthorId = authorId;
            recipe.AverageRating = 0;
            foreach(var ingredient in dto.Ingredients)
            {
                recipe.RecipeIngredients.Add(new ReciepeIngridientMap
                {
                    Recipe = recipe,
                    IngredientId = ingredient.IngredientId,
                    Amount = ingredient.Amount
                });
            }
            var savedRecipe = await recipeRepository.CreateRecipeAsync(recipe);
            cache.Remove("all_recipes_cache");
            var fullRecipe = await recipeRepository.GetRecipeByIdAsync(savedRecipe.Id);
            return mapper.Map<RecipeDetailDto>(fullRecipe);
        }

        public async Task<bool> DeleteRecipeAsync(int id, int currentUserId, string currentUserRole)
        {
            var recipe = await recipeRepository.GetRecipeByIdAsync(id);
            if (recipe == null)
                return false;
            if (recipe.AuthorId != currentUserId && !string.Equals(currentUserRole, "Moder", StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("You can`t delete this recipe");
            var isDeleted = await recipeRepository.DeleteRecipeAsync(id);
            if(isDeleted)
                cache.Remove("all_recipes_cache");
            return isDeleted;
        }

        public async Task<IEnumerable<RecipeDto>> GetAllRecipesAsync(string? search = null, int? categoryId = null)
        {
            string cacheKey = "all_recipes_cache";
            if(!string.IsNullOrWhiteSpace(search) || categoryId.HasValue)
            {
                var recipes = await recipeRepository.GetRecipesAsync();
                if (!string.IsNullOrWhiteSpace(search))
                    recipes = recipes.Where(r => r.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
                if (categoryId.HasValue)
                    recipes = recipes.Where(r => r.CategoryId == categoryId.Value);
                var result = new List<RecipeDto>();
                foreach (var recipe in recipes)
                {
                    result.Add(mapper.Map<RecipeDto>(recipe));
                }
                return result;
            }
            if(!cache.TryGetValue(cacheKey, out List<RecipeDto>? cachedRecipes))
            {
                var dbRecipes = await recipeRepository.GetRecipesAsync();
                cachedRecipes = mapper.Map<List<RecipeDto>>(dbRecipes);
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
                cache.Set(cacheKey, cachedRecipes, cacheOptions);
            }
            return cachedRecipes!;
        }

        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            var categories = await recipeRepository.GetCategoriesAsync();
            return mapper.Map<List<CategoryDto>>(categories);
        }

        public async Task<List<IngredientDto>> GetIngredientsAsync(string? search = null)
        {
            if (!string.IsNullOrWhiteSpace(search))
            {
                var ingredients = await recipeRepository.GetIngredientsAsync(search);
                return mapper.Map<List<IngredientDto>>(ingredients);
            }
            string cacheKey = "all_ingredients";
            if(!cache.TryGetValue(cacheKey, out List<IngredientDto>? cachedIngredients))
            {
                var dbIngredients = await recipeRepository.GetIngredientsAsync();
                cachedIngredients = mapper.Map<List<IngredientDto>>(dbIngredients);
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
                    .SetSlidingExpiration(TimeSpan.FromMinutes(2));
                cache.Set(cacheKey, cachedIngredients, cacheOptions);
            }
            return cachedIngredients!;
        }

        public async Task<RecipeDetailDto?> GetRecipeByIdAsync(int id)
        {
            var recipe = await recipeRepository.GetRecipeByIdAsync(id);
            if (recipe == null) return null;
            var recipeDetailDto = mapper.Map<RecipeDetailDto>(recipe);
            var reviews = await reviewRepository.GetReviewsByRecipeIdAsync(id);
            recipeDetailDto.Reviews = mapper.Map<List<ReviewDto>>(reviews);
            return recipeDetailDto;
        }

        public async Task<RecipeDetailDto> UpdateRecipeAsync(int id, SaveRecipeDto dto, int currentUserId)
        {
            var existingRecipe = await recipeRepository.GetRecipeByIdAsync(id);
            if (existingRecipe == null)
                throw new KeyNotFoundException("Recipe not found");
            if (existingRecipe.AuthorId != currentUserId)
                throw new UnauthorizedAccessException("You can`t update this recipe");
            ValidateRecipeData(dto);
            mapper.Map(dto, existingRecipe);
            existingRecipe.RecipeIngredients.Clear();
            foreach(var ingredient in dto.Ingredients)
            {
                existingRecipe.RecipeIngredients.Add(new ReciepeIngridientMap
                {
                    RecipeId = existingRecipe.Id,
                    IngredientId = ingredient.IngredientId,
                    Amount = ingredient.Amount
                });
            }
            var updateRecipe = await recipeRepository.UpdateRecipeAsync(existingRecipe);
            var fullRecipe = await recipeRepository.GetRecipeByIdAsync(updateRecipe.Id);
            return mapper.Map<RecipeDetailDto>(fullRecipe);
        }
        

        private void ValidateRecipeData(SaveRecipeDto dto)
        {
            if(string.IsNullOrEmpty(dto.Title))
                throw new ArgumentException("Title is required.");
            if(string.IsNullOrEmpty(dto.Description))
                throw new ArgumentException("Description is required.");
            if (string.IsNullOrEmpty(dto.Instructions))
                throw new ArgumentException("Instructions are required");
            if(dto.CookingTime <= 0)
                throw new ArgumentException("Cooking time must be greater than zero.");
            if(dto.Ingredients == null || !dto.Ingredients.Any())
                throw new ArgumentException("At least one ingredient is required.");
        }
    }
}
