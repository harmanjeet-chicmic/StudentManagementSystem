using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Interfaces.Services;
using StudentManagement.Domain.Entities;
using System.Security.Claims;
using StudentManagement.Application.DTOs.Students;
namespace StudentManagement.API.Controllers
{
    [ApiController]
    [Route("api/students")]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        private string GetUserRole()
        {
            return User.FindFirstValue(ClaimTypes.Role)!;
        }

        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> CreateStudent(StudentCreateDto dto)
        {
            var teacherId = GetUserId();
            var student = await _studentService.CreateStudentAsync(dto, teacherId);

            return Ok(new StudentResponseDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email
            });
        }

        [HttpGet]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetStudents(int page = -1, int pageSize = -1)
        {
            var students = await _studentService.GetStudentsAsync(page, pageSize);

            var response = students.Select(s => new StudentResponseDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var requesterId = GetUserId();
            var role = GetUserRole();

            var student = await _studentService.GetStudentByIdAsync(id, requesterId, role);

            if (student == null)
                return Forbid();

            return Ok(student);
        }


        [HttpPut("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> UpdateStudent(int id, StudentUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch");

            await _studentService.UpdateStudentAsync(dto);
            return Ok("Student updated successfully");
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            await _studentService.SoftDeleteStudentAsync(id);
            return Ok("Student deleted successfully");
        }
    }
}
