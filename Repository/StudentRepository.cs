using Microsoft.EntityFrameworkCore;
using StudentCourseManagement.Data;
using StudentCourseManagement.Models;
using StudentCourseManagement.Repositories.Interfaces;

namespace StudentCourseManagement.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public Course? GetCourseById(int courseId)
        => _context.Courses.Find(courseId);

    public void Add(Student student)
    {
        _context.Students.Add(student);
        _context.SaveChanges();
    }

    public IEnumerable<Student> GetAll()
        => _context.Students.Include(s => s.Course).ToList();

    public Student? GetById(int id)
    => _context.Students.Include(s => s.Course)
        .FirstOrDefault(s => s.StudentId == id);

    public void Update(Student student)
    {
        _context.Students.Update(student);
        _context.SaveChanges();
    }

    public void Delete(Student student)
    {
        _context.Students.Remove(student);
        _context.SaveChanges();
    }

}
