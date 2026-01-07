using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Interfaces.Repositories
{
    public interface IMarksRepository
    {
        Task<List<Marks>> GetByStudentIdAsync(int studentId);
        Task AddAsync(Marks marks);
    }
}
