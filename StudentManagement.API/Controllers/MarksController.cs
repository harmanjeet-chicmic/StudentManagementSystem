using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.Interfaces.Services;
using StudentManagement.Domain.Entities;
using System.Security.Claims;
using StudentManagement.Application.DTOs.Marks;
using StudentManagement.Domain.Entities;

namespace StudentManagement.API.Controllers
{
    [ApiController]
    [Route("api/marks")]
    [Authorize]
    public class MarksController : ControllerBase
    {
        private readonly IMarksService _marksService;

        public MarksController(IMarksService marksService)
        {
            _marksService = marksService;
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
        public async Task<IActionResult> AddMarks(MarksCreateDto dto)
        {
            var marks = new Marks
            {
                StudentId = dto.StudentId,
                ObtainedMarks = dto.ObtainedMarks,
                TotalMarks = dto.TotalMarks
            };

            await _marksService.AddMarksAsync(marks);
            return Ok("Marks added successfully");
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetMarksByStudent(int studentId)
        {
            var requesterId = GetUserId();
            var role = GetUserRole();

            //for getting marks
            var marks = await _marksService.GetMarksByStudentAsync(studentId, requesterId, role);
            var response = marks.Select(m => new MarksResponseDto
            {
                StudentId = m.StudentId,
                ObtainedMarks = m.ObtainedMarks,
                TotalMarks = m.TotalMarks
            });

            return Ok(response);

        }
    }
}
