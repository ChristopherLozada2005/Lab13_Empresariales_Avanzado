using Lab13.Models;
using Lab13.Request;
using Lab13.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lab13.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly SchoolContext _context;
        public CoursesController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IEnumerable<CourseResponse> GetAll()
        {
            var courses = _context.Courses.Where(x=>x.Active == true).ToList();

            var response = courses.Select(c => new CourseResponse
            {
                Id = c.CourseID,
                Name = c.Name,
                Credit = c.Credit   
            }).ToList();

            return response;
        }

        [HttpPost]
        public void Insert(CourseRequestInsert request)
        {
                var course = new Course
                {
                    Name = request.Name,
                    Credit = request.Credit,
                    Active = true
                };
                _context.Courses.Add(course);
                _context.SaveChanges();
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, CourseRequestUpdate request)
        {
            var course = _context.Courses.FirstOrDefault(c => c.CourseID == id && c.Active);

            course.Name = request.Name;
            course.Credit = request.Credit;

            _context.SaveChanges();
            return Ok(new { Message = "Actualizado con exito" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var course = _context.Courses.FirstOrDefault(c => c.CourseID == id && c.Active);

            course.Active = false;

            _context.SaveChanges();
            return Ok(new { Message = "Eliminado" });
        }
    }
}
