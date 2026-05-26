using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BackEnd.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Unit
    {
        Gram,
        Milliliter,
        Piece,
        [Display(Name = "Tea Spoon")]
        Teaspoon,
        [Display(Name = "Table Spoon")]
        Tablespoon,
        Cup,
        Ounce,
        Pound
    }
}
