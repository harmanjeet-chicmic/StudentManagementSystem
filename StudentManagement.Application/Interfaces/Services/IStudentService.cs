using StudentManagement.Domain.Entities;
using StudentManagement.Application.DTOs.Students;

namespace StudentManagement.Application.Interfaces.Services
{
    public interface IStudentService
    {
        Task<Student> CreateStudentAsync(StudentCreateDto dto, int teacherId);
        Task<Student?> GetStudentByIdAsync(int studentId, int requesterId, string role);
        Task<List<Student>> GetStudentsAsync(int page, int pageSize);
       Task UpdateStudentAsync(StudentUpdateDto dto);
        Task SoftDeleteStudentAsync(int studentId);
    }
}
