using System.ComponentModel.DataAnnotations;

namespace StudentCourseManagement.DTOs
{
    public class StudentCreateDto
    {
        [Required]
        public string StudentName { get; set; }

        [Required]
        public DateTime DOB { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public int CourseId { get; set; }
    }
}
