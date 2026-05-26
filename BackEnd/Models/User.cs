using System.ComponentModel.DataAnnotations;

namespace BackEnd.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public required string Email { get; set; }
        public required string Password { get; set; }
        [StringLength(30)]
        public string? FirstName { get; set; }
        [StringLength(30)]
        public string? LastName { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public ICollection<Recipe> UserRecipes { get; set; } = new List<Recipe>();
        public ICollection<Review> UserReviews { get; set; } = new List<Review>();
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
