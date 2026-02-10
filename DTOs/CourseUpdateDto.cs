using System.ComponentModel.DataAnnotations;

namespace StudentCourseManagement.DTOs;

public class CourseUpdateDto
{
    [Required]
    public required string CourseName { get; set; }

    [Range(1, 10)]
    public int Duration { get; set; }
}
