using Microsoft.AspNetCore.Mvc;
using StudentRecordsAPI.DTOs.Students;
using StudentRecordsAPI.Services;

namespace StudentRecordsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentReadDto>>> GetStudents()
        {
            var students = await _studentService.GetAllAsync();
            return Ok(students);
        }

        // GET: api/students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentReadDto>> GetStudent(int id)
        {
            var student = await _studentService.GetByIdAsync(id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<StudentReadDto>> CreateStudent(StudentCreateDto dto)
        {
            try
            {
                var student = await _studentService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetStudent),
                    new { id = student.Id },
                    student);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, StudentUpdateDto dto)
        {
            try
            {
                var updated = await _studentService.UpdateAsync(id, dto);

                if (!updated)
                    return NotFound();

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var deleted = await _studentService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        // GET: api/students/5/enrollments
        [HttpGet("{id}/enrollments")]
        public async Task<IActionResult> GetStudentEnrollments(
            int id,
            [FromServices] IEnrollmentService enrollmentService)
        {
            try
            {
                var enrollments = await enrollmentService.GetStudentEnrollmentsAsync(id);
                return Ok(enrollments);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}