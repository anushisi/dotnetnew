
using Microsoft.AspNetCore.Mvc;
using newcrudApp.Data;
using newcrudApp.Models;

namespace newcrudApp.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] StudentRegister request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("All fields are required");
            }

            var student = new StudentRegister
            {
                FullName = request.FullName,
                Email = request.Email,
                Password = request.Password
            };

            // Persist to database
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Student registered successfully",
                studentId = student.Id
            });
        }
    }
}