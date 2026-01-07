using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Interfaces.Repositories;
using StudentManagement.Domain.Entities;
using StudentManagement.Infrastructure.Data.DbContext;

namespace StudentManagement.Infrastructure.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly ApplicationDbContext _context;

        public TeacherRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Teacher?> GetByEmailAsync(string email)
        {
            return await _context.Teachers
                                 .FirstOrDefaultAsync(t => t.Email == email);
        }
    }
}
