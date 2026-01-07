using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Interfaces.Repositories;
using StudentManagement.Domain.Entities;
using StudentManagement.Infrastructure.Data.DbContext;

namespace StudentManagement.Infrastructure.Repositories
{
    public class MarksRepository : IMarksRepository
    {
        private readonly ApplicationDbContext _context;

        public MarksRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Marks>> GetByStudentIdAsync(int studentId)
        {
            return await _context.Marks
                                 .Where(m => m.StudentId == studentId)
                                 .ToListAsync();
        }

        public async Task AddAsync(Marks marks)
        {
            await _context.Marks.AddAsync(marks);
            await _context.SaveChangesAsync();
        }
    }
}
