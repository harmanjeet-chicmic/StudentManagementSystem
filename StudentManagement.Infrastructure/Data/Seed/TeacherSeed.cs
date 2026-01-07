using Microsoft.EntityFrameworkCore;
using StudentManagement.Domain.Entities;
using StudentManagement.Domain.Enums;

namespace StudentManagement.Infrastructure.Seed
{
    public static class TeacherSeed
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Teacher>().HasData(
                new Teacher
                {
                    Id = 1,
                    FullName = "System Teacher",
                    Email = "teacher@system.com",
                    PasswordHash = "admin",
                    Role = UserRole.Teacher
                }
            );
        }
    }
}
