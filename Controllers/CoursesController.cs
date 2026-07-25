using Microsoft.AspNetCore.Mvc;
using StudentRecordsAPI.DTOs.Courses;
using StudentRecordsAPI.Services;

namespace StudentRecordsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // GET: api/courses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseReadDto>>> GetCourses()
        {
            var courses = await _courseService.GetAllAsync();
            return Ok(courses);
        }

        // GET: api/courses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CourseReadDto>> GetCourse(int id)
        {
            var course = await _courseService.GetByIdAsync(id);

            if (course == null)
                return NotFound();

            return Ok(course);
        }

        // POST: api/courses
        [HttpPost]
        public async Task<ActionResult<CourseReadDto>> CreateCourse(CourseCreateDto dto)
        {
            try
            {
                var course = await _courseService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetCourse),
                    new { id = course.Id },
                    course);
            }
            catch (InvalidOperationException ex)
            {
                // Department does not exist
                return BadRequest(ex.Message);
            }
        }
    }
}