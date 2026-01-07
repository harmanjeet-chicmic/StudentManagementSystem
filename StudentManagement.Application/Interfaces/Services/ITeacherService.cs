using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Interfaces.Services
{
    public interface ITeacherService
    {
        Task<Teacher?> GetByEmailAsync(string email);
    }
}
