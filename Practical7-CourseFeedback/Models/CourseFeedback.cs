using System.ComponentModel.DataAnnotations;

namespace Practical7_CourseFeedback.Models
{
    public class CourseFeedback
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Student name is required")]
        [StringLength(60, ErrorMessage = "Name can be at most 60 characters")]
        public string StudentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a course")]
        public string Course { get; set; } = string.Empty;

        [Required(ErrorMessage = "Comments are required")]
        [StringLength(400, MinimumLength = 10, ErrorMessage = "Comments must be 10 to 400 characters")]
        public string Comments { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; } = 5;
    }
}
