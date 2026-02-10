using StudentCourseManagement.Data;
using StudentCourseManagement.Models;
using StudentCourseManagement.Repositories.Interfaces;

namespace StudentCourseManagement.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly AppDbContext _context;

    public CourseRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Course course)
    {
        _context.Courses.Add(course);
        _context.SaveChanges();
    }

    public IEnumerable<Course> GetAll()
        => _context.Courses.ToList();

    public Course? GetById(int id)
    => _context.Courses.Find(id);

    public void Update(Course course)
    {
        _context.Courses.Update(course);
        _context.SaveChanges();
    }

    public void Delete(Course course)
    {
        _context.Courses.Remove(course);
        _context.SaveChanges();
    }
}
