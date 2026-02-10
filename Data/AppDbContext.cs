using Microsoft.EntityFrameworkCore;
using StudentCourseManagement.Models;

namespace StudentCourseManagement.Data
{
    // AppDbContext acts as a bridge between C# models and the SQL database
    // It tells Entity Framework:
    // 1. Which tables exist
    // 2. How they are related
    // 3. What constraints should be applied
    public class AppDbContext : DbContext
    {
        // Constructor: receives database configuration from Program.cs
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSet represents a table in the database
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }

        // Used to configure relationships and constraints
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // UNIQUE constraint on Student Email
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email)
                .IsUnique();

            // One Course -> Many Students relationship
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Course)          // Student has one Course
                .WithMany(c => c.Students)      // Course has many Students
                .HasForeignKey(s => s.CourseId) // Foreign key
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting course if students exist
        }
    }
}
