using Lab13.Models;
using Lab13.Request;
using Lab13.Response;
using Microsoft.AspNetCore.Mvc;

namespace Lab13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradesController : ControllerBase
    {
        private readonly SchoolContext _context;

        public GradesController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IEnumerable<GradeResponse> GetAll()
        {
            var grades = _context.Grades.Where(g => g.Active).ToList();

            return grades.Select(g => new GradeResponse
            {
                Id = g.GradeID,
                Name = g.Name,
                Description = g.Description
            });
        }

        [HttpPost]
        public IActionResult Insert(GradeRequestInsert request)
        {
            var grade = new Grade
            {
                Name = request.Name,
                Description = request.Description,
                Active = true
            };

            _context.Grades.Add(grade);
            _context.SaveChanges();

            return Ok(new { Message = "Grade created successfully." });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, GradeRequestUpdate request)
        {
            var grade = _context.Grades.FirstOrDefault(g => g.GradeID == id && g.Active);
            if (grade == null)
            {
                return NotFound(new { Message = "Grade not found." });
            }

            grade.Name = request.Name;
            grade.Description = request.Description;

            _context.SaveChanges();
            return Ok(new { Message = "Grade updated successfully." });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var grade = _context.Grades.FirstOrDefault(g => g.GradeID == id && g.Active);
            if (grade == null)
            {
                return NotFound(new { Message = "Grade not found." });
            }

            grade.Active = false;

            _context.SaveChanges();
            return Ok(new { Message = "Grade deleted successfully." });
        }
    }
}