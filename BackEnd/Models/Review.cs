using System.ComponentModel.DataAnnotations;

namespace BackEnd.Models
{
    public class Review
    {
        public int Id { get; set; }
        [Required]
        [Range(1,5)]
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int RecipeId { get; set; }
        public Recipe Recipe { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
