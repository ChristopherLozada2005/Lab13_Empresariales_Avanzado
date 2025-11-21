using Lab13.Models;
using Lab13.Request;
using Lab13.Response;
using Microsoft.AspNetCore.Mvc;

namespace Lab13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly SchoolContext _context;

        public StudentsController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IEnumerable<StudentResponse> GetAll()
        {
            var students = _context.Students.Where(s => s.Active).ToList();

            return students.Select(s => new StudentResponse
            {
                Id = s.StudentID,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Phone = s.Phone,
                Email = s.Email,
                GradeID = s.GradeID
            });
        }

        [HttpPost]
        public IActionResult Insert(StudentRequestInsert request)
        {
            var student = new Student
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Phone = request.Phone,
                Email = request.Email,
                GradeID = request.GradeID,
                Active = true
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok(new { Message = "Student created successfully." });
        }
    }
}