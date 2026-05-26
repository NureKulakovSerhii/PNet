using BackEnd.Dto.RecipeDto;
using BackEnd.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeController(IRecipeService recipeService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllRecipes([FromQuery] string? search = null, int? categoryId = null)
        {
            var recipes = await recipeService.GetAllRecipesAsync(search, categoryId);
            return Ok(recipes);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRecipeById(int id)
        {
            var recipe = await recipeService.GetRecipeByIdAsync(id);
            if (recipe == null)
                return NotFound(new { Message = "Recipe was not found" });
            return Ok(recipe);
        }
        [Authorize]
        [HttpPost("create-recipe")]
        public async Task<IActionResult> CreateRecipe([FromBody] SaveRecipeDto dto)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                var createdRecipe = await recipeService.CreateRecipeAsync(dto, currentUserId);
                return CreatedAtAction(nameof(GetRecipeById), new { id = createdRecipe.Id }, createdRecipe);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SaveRecipeDto dto)
        {
            try
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                var updatedRecipe = await recipeService.UpdateRecipeAsync(id, dto, currentUserId);
                return Ok(updatedRecipe);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = "Recipe was not found" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }


        [Authorize(Roles = "Moder")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                  ?? User.FindFirst("id")?.Value
                                  ?? User.FindFirst("sub")?.Value;
                if (string.IsNullOrEmpty(userIdClaim))
                    return Unauthorized(new { Message = "User ID not found in token" });
                var currentUserId = int.Parse(userIdClaim);
                var currentUserRole = User.FindFirst(ClaimTypes.Role)?.Value
                                      ?? User.FindFirst("role")?.Value;
                currentUserRole = currentUserRole?.Trim();
                var result = await recipeService.DeleteRecipeAsync(id, currentUserId, currentUserRole);
                if (!result)
                    return NotFound(new { Message = "Recipe was not found" });

                return Ok(new { Message = "Recipe was deleted" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
        }
        [HttpGet("get-ingredients")]
        public async Task<IActionResult> GetIngredients([FromQuery] string? search = null)
        {
            var ingredients = await recipeService.GetIngredientsAsync(search);
            return Ok(ingredients);
        }
        [HttpGet("get-categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await recipeService.GetCategoriesAsync();
            return Ok(categories);
        }
    }
}

