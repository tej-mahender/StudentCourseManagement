using StudentCourseManagement.DTOs;
using StudentCourseManagement.Models;
using StudentCourseManagement.Repositories.Interfaces;
using StudentCourseManagement.Services.Interfaces;

namespace StudentCourseManagement.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _repo;

    public CourseService(ICourseRepository repo)
    {
        _repo = repo;
    }

    public CourseResponseDto Create(CourseCreateDto dto)
    {
        var course = new Course
        {
            CourseName = dto.CourseName,
            Duration = dto.Duration
        };

        _repo.Add(course);

        return new CourseResponseDto
        {
            CourseId = course.CourseId,
            CourseName = course.CourseName,
            Duration = course.Duration
        };
    }

    public IEnumerable<CourseResponseDto> GetCourses()
        => _repo.GetAll().Select(c => new CourseResponseDto
        {
            CourseId = c.CourseId,
            CourseName = c.CourseName,
            Duration = c.Duration
        });

    public IEnumerable<CourseResponseDto> GetAll()
    => _repo.GetAll().Select(c => new CourseResponseDto
    {
        CourseId = c.CourseId,
        CourseName = c.CourseName,
        Duration = c.Duration
    });

    public CourseResponseDto GetById(int id)
    {
        var course = _repo.GetById(id)
            ?? throw new KeyNotFoundException("Course not found");

        return new CourseResponseDto
        {
            CourseId = course.CourseId,
            CourseName = course.CourseName,
            Duration = course.Duration
        };
    }

    public void Update(int id, CourseUpdateDto dto)
    {
        var course = _repo.GetById(id)
            ?? throw new KeyNotFoundException("Course not found");

        course.CourseName = dto.CourseName;
        course.Duration = dto.Duration;

        _repo.Update(course);
    }

    public void Delete(int id)
    {
        var course = _repo.GetById(id)
            ?? throw new KeyNotFoundException("Course not found");

        _repo.Delete(course);
    }

}
