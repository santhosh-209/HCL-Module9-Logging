using HCL_Module9_Logging.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace HCL_Module9_Logging.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Alice", Department = "IT" },
            new Student { Id = 2, Name = "Bob", Department = "CSE" },
            new Student { Id = 3, Name = "Charlie", Department = "ECE" }
        };
        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }
        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            try
            {
                if (id == 99)
                {
                    throw new InvalidOperationException("Simulated unexpected error.");
                }
                var student = students.FirstOrDefault(s => s.Id == id);
                if (student == null)
                {
                    _logger.LogWarning("Student with ID {StudentId} not found", id);
                    return NotFound("Student not found");
                }
                _logger.LogInformation("Student with ID {StudentId} retrieved successfully", id);
                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while retrieving student ID {StudentId}", id);
                return StatusCode(500, "Internal Server Error");
            }
        }
    }
}