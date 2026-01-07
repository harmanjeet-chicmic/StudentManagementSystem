using StudentManagement.Application.Interfaces.Repositories;
using StudentManagement.Application.Interfaces.Services;
using StudentManagement.Domain.Entities;

namespace StudentManagement.Application.Services
{
    public class MarksService : IMarksService
    {
        private readonly IMarksRepository _marksRepository;

        public MarksService(IMarksRepository marksRepository)
        {
            _marksRepository = marksRepository;
        }

        public async Task AddMarksAsync(Marks marks)
        {
            await _marksRepository.AddAsync(marks);
        }

        /// <summary>
        /// Get Marks by student
        /// </summary>
        /// <param name="studentId"></param>
        /// <param name="requesterId"></param>
        /// <param name="role"></param>
        /// <returns></returns>
        public async Task<List<Marks>> GetMarksByStudentAsync(int studentId, int requesterId, string role)
        {
            if (role == "Student" && studentId != requesterId)
                return new List<Marks>();

            return await _marksRepository.GetByStudentIdAsync(studentId);
        }
    }
}
