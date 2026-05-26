using System.ComponentModel.DataAnnotations;

namespace BackEnd.Dto.ReviewDtos
{
    public class LeaveReviewDto
    {
        [Required]
        [Range(1,5)]
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}