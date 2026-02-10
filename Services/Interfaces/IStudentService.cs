using StudentCourseManagement.DTOs;

namespace StudentCourseManagement.Services.Interfaces;

public interface IStudentService
{
    StudentResponseDto Enroll(StudentCreateDto dto);
    IEnumerable<StudentResponseDto> GetAll();
    StudentResponseDto GetById(int id);
    void Update(int id, StudentUpdateDto dto);
    void Delete(int id);
}
