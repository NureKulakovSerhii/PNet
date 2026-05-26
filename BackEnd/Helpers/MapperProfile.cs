using AutoMapper;
using BackEnd.Dto.RecipeDto;
using BackEnd.Dto.ReviewDtos;
using BackEnd.Models;

namespace BackEnd.Helpers
{
    public class MapperProfile: Profile
    {
        public MapperProfile()
        {
            CreateMap<Recipe, RecipeDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => $"{src.Author.FirstName} {src.Author.LastName}"))
                .ForMember(dest => dest.TotalCalories, opt => opt.MapFrom(src => src.CalculateTotalCallories()));

            CreateMap<Recipe, RecipeDetailDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => $"{src.Author.FirstName} {src.Author.LastName}"))
                .ForMember(dest => dest.TotalCalories, opt => opt.MapFrom(src => src.CalculateTotalCallories()))
                .ForMember(dest => dest.Ingredients, opt => opt.MapFrom(src => src.RecipeIngredients));

            CreateMap<ReciepeIngridientMap, IngredientLineDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Ingredient.Name))
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
                .ForMember(dest => dest.UnitStr, opt => opt.MapFrom(src => src.Ingredient.Unit.ToString()));

            CreateMap<SaveRecipeDto, Recipe>()
                .ForMember(dest => dest.RecipeIngredients, opt => opt.Ignore());

            CreateMap<LeaveReviewDto, Review>();
            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => $"{src.User.FirstName} {src.User.LastName}"));

            CreateMap<Ingredient, IngredientDto>();
            CreateMap<Category, CategoryDto>();
        }
    }
}
