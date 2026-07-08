using Microsoft.AspNetCore.Mvc;
using StudentRecordsAPI.DTOs;
using StudentRecordsAPI.Services;

namespace StudentRecordsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        // Task 2----- REST API Endpoints

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentReadDto>>> GetStudents()
        {
            var students = await _service.GetAllAsync();

            return Ok(students);
        }

        // GET: api/one student by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentReadDto>> GetStudent(int id)
        {
            var student = await _service.GetByIdAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<StudentReadDto>> CreateStudent(StudentCreateDto studentDto)
        {
            var createdStudent = await _service.CreateAsync(studentDto);

            return CreatedAtAction(
                nameof(GetStudent),
                new { id = createdStudent.Id },
                createdStudent);
        }

        // PUT: api/one student by ID
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, StudentUpdateDto studentDto)
        {
            var updated = await _service.UpdateAsync(id, studentDto);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/one student by ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}

// ------Bonus Task




//[HttpGet("search")]
        //public async Task<ActionResult<IEnumerable<Student>>> SearchStudents(string name)
        //{
            //var results = await _context.Students
                //.Where(s => s.FullName.ToLower().Contains(name.ToLower()))
                //.ToListAsync();

            //if (!results.Any())
           // {
                //return NotFound("No students found with that name.");
            //}

            //return Ok(results);
       // }
    //}
//}

