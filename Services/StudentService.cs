using StudentCourseManagement.DTOs;
using StudentCourseManagement.Models;
using StudentCourseManagement.Repositories.Interfaces;
using StudentCourseManagement.Services.Interfaces;

namespace StudentCourseManagement.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;

    public StudentService(IStudentRepository repo)
    {
        _repo = repo;
    }

    public StudentResponseDto Enroll(StudentCreateDto dto)
    {
        var course = _repo.GetCourseById(dto.CourseId);
        if (course == null)
            throw new ArgumentException("Invalid CourseId");

        var student = new Student
        {
            StudentName = dto.StudentName,
            Email = dto.Email,
            DOB = dto.DOB,
            CourseId = course.CourseId
        };

        _repo.Add(student);

        return new StudentResponseDto
        {
            StudentId = student.StudentId,
            StudentName = student.StudentName,
            Email = student.Email,
            Course = course.CourseName
        };
    }

    public IEnumerable<StudentResponseDto> GetStudents()
        => _repo.GetAll().Select(s => new StudentResponseDto
        {
            StudentId = s.StudentId,
            StudentName = s.StudentName,
            Email = s.Email,
            Course = s.Course.CourseName
        });

    public IEnumerable<StudentResponseDto> GetAll()
    => _repo.GetAll().Select(s => new StudentResponseDto
    {
        StudentId = s.StudentId,
        StudentName = s.StudentName,
        Email = s.Email,
        Course = s.Course.CourseName
    });

    public StudentResponseDto GetById(int id)
    {
        var student = _repo.GetById(id)
            ?? throw new KeyNotFoundException("Student not found");

        return new StudentResponseDto
        {
            StudentId = student.StudentId,
            StudentName = student.StudentName,
            Email = student.Email,
            Course = student.Course.CourseName
        };
    }

    public void Update(int id, StudentUpdateDto dto)
    {
        var student = _repo.GetById(id)
            ?? throw new KeyNotFoundException("Student not found");

        var course = _repo.GetCourseById(dto.CourseId)
            ?? throw new ArgumentException("Invalid CourseId");

        student.StudentName = dto.StudentName;
        student.Email = dto.Email;
        student.DOB = dto.DOB;
        student.CourseId = course.CourseId;

        _repo.Update(student);
    }

    public void Delete(int id)
    {
        var student = _repo.GetById(id)
            ?? throw new KeyNotFoundException("Student not found");

        _repo.Delete(student);
    }

}
