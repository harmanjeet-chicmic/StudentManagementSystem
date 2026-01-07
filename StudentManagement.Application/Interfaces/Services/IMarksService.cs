using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Interfaces.Services
{
    public interface IMarksService
    {
        Task AddMarksAsync(Marks marks);
        Task<List<Marks>> GetMarksByStudentAsync(int studentId, int requesterId, string role);
    }
}
