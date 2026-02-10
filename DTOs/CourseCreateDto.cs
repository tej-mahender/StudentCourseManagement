using System.ComponentModel.DataAnnotations;

namespace StudentCourseManagement.DTOs
{
    public class CourseCreateDto
    {
        [Required]
        public required string CourseName { get; set; }

        [Range(1, 6)]
        public int Duration { get; set; }
    }
}
