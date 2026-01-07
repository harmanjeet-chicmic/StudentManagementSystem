using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Interfaces.Repositories
{
    public interface ITeacherRepository
    {
        Task<Teacher?> GetByEmailAsync(string email);
    }
}
