using StudentManagement.Application.Interfaces.Repositories;
using StudentManagement.Application.Interfaces.Services;
using StudentManagement.Domain.Entities;
using StudentManagement.Application.DTOs.Students;
using Microsoft.AspNetCore.Identity;
namespace StudentManagement.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<Student> CreateStudentAsync(StudentCreateDto dto, int teacherId)
        {
            var hasher = new PasswordHasher<Student>();

            var student = new Student
            {
                FullName = dto.FullName,
                Email = dto.Email,
                CreatedByTeacherId = teacherId
            };

            student.PasswordHash = hasher.HashPassword(student, dto.Password);

            await _studentRepository.AddAsync(student);
            return student;
        }



        public async Task<Student?> GetStudentByIdAsync(int studentId, int requesterId, string role)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null)
                return null;

            if (role == "Student" && student.Id != requesterId)
                return null;

            return student;
        }

        public async Task<List<Student>> GetStudentsAsync(int page, int pageSize)
        {
            var students = await _studentRepository.GetAllAsync();
            if (page < 0 || pageSize < 0)
                return students;
            return students
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public async Task UpdateStudentAsync(StudentUpdateDto dto)
        {
            var student = await _studentRepository.GetByIdAsync(dto.Id);
            if (student == null)
                return;

            student.FullName = dto.FullName;
            student.Email = dto.Email;

            await _studentRepository.UpdateAsync(student);
        }


        public async Task SoftDeleteStudentAsync(int studentId)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null)
                return;

            student.IsDeleted = true;
            await _studentRepository.UpdateAsync(student);
        }
    }
}
