using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.DTOs.Auth;
using StudentManagement.Application.Interfaces.Services;
using StudentManagement.Infrastructure.Auth.Jwt;
using Microsoft.AspNetCore.Identity;
using StudentManagement.Domain.Entities;

namespace StudentManagement.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ITeacherService _teacherService;
        private readonly IStudentService _studentService;
        private readonly JwtTokenGenerator _jwt;

        public AuthController(
            ITeacherService teacherService,
            IStudentService studentService,
            JwtTokenGenerator jwt)
        {
            _teacherService = teacherService;
            _studentService = studentService;
            _jwt = jwt;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            
            var teacher = await _teacherService.GetByEmailAsync(request.Email);
            if (teacher != null && request.Password == "admin")
            {
                var token = _jwt.GenerateToken(teacher.Id, "Teacher");
                return Ok(new { token, role = "Teacher" });
            }

            var students = await _studentService.GetStudentsAsync(-1, -1);
            var student = students.FirstOrDefault(s => s.Email == request.Email);

            if (student != null)
            {
                var hasher = new PasswordHasher<Student>();
                var result = hasher.VerifyHashedPassword(student, student.PasswordHash, request.Password);

                if (result == PasswordVerificationResult.Success)
                {
                    var token = _jwt.GenerateToken(student.Id, "Student");
                    return Ok(new { token, role = "Student" });
                }
            }


            return Unauthorized("Invalid credentials");
        }

    }
}
