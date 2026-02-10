using StudentCourseManagement.DTOs;

namespace StudentCourseManagement.Services.Interfaces;

public interface ICourseService
{
    CourseResponseDto Create(CourseCreateDto dto);
    IEnumerable<CourseResponseDto> GetAll();
    CourseResponseDto GetById(int id);
    void Update(int id, CourseUpdateDto dto);
    void Delete(int id);
}
