using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentCourseManagement.Models
{
    public class Course
    {
        // Primary Key
        public int CourseId { get; set; }
        public required string CourseName { get; set; }
        public int Duration { get; set; }

        // One Course -> Many Students
        public ICollection<Student>? Students { get; set; }
    }
}
