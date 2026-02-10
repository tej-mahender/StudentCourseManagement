using StudentCourseManagement.Models;

namespace StudentCourseManagement.Repositories.Interfaces;

public interface ICourseRepository
{
    void Add(Course course);
    Course? GetById(int id);
    IEnumerable<Course> GetAll();
    void Update(Course course);
    void Delete(Course course);
}
