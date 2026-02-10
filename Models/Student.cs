using System;
using System.ComponentModel.DataAnnotations;

namespace StudentCourseManagement.Models
{
    public class Student
    {
        // Primary Key
        public int StudentId { get; set; }
        public required string StudentName { get; set; }
        public DateTime DOB { get; set; }
        public required string Email { get; set; }
        // Foreign Key
        public int CourseId { get; set; }
        //Each Student is enrolled in one Course
        public Course? Course { get; set; }
    }
}
