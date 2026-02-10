using System.ComponentModel.DataAnnotations;

namespace StudentCourseManagement.DTOs;

public class StudentUpdateDto
{
    [Required]
    public required string StudentName { get; set; }

    [Required]
    public DateTime DOB { get; set; }

    [Required, EmailAddress]
    public required string Email { get; set; }

    [Required]
    public int CourseId { get; set; }
}
