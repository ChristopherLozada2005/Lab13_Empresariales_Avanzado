using Lab13.Models;
using Lab13.Request;
using Lab13.Response;
using Microsoft.AspNetCore.Mvc;

namespace Lab13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly SchoolContext _context;

        public EnrollmentsController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IEnumerable<EnrollmentResponse> GetAll()
        {
            var enrollments = _context.Enrollments.Where(e => e.Active).ToList();

            return enrollments.Select(e => new EnrollmentResponse
            {
                Id = e.EnrollmentID,
                Date = e.Date,
                StudentID = e.StudentID,
                CourseID = e.CourseID
            });
        }

        [HttpPost]
        public IActionResult Insert(EnrollmentRequestInsert request)
        {
            var enrollment = new Enrollment
            {
                Date = request.Date,
                StudentID = request.StudentID,
                CourseID = request.CourseID,
                Active = true
            };

            _context.Enrollments.Add(enrollment);
            _context.SaveChanges();

            return Ok(new { Message = "Enrollment created successfully." });
        }
    }
}