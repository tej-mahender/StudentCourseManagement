using StudentCourseManagement.Models;

namespace StudentCourseManagement.Repositories.Interfaces;

public interface IStudentRepository
{
    Course? GetCourseById(int courseId);
    Student? GetById(int id);
    IEnumerable<Student> GetAll();
    void Add(Student student);
    void Update(Student student);
    void Delete(Student student);
}
