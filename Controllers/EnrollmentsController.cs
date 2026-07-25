using Microsoft.AspNetCore.Mvc;
using StudentRecordsAPI.DTOs.Enrollments;
using StudentRecordsAPI.Services;

namespace StudentRecordsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        // POST: api/enrollments
        [HttpPost]
        public async Task<ActionResult<EnrollmentReadDto>> CreateEnrollment(EnrollmentCreateDto dto)
        {
            try
            {
                var enrollment = await _enrollmentService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetStudentEnrollments),
                    new { studentId = enrollment.StudentId },
                    enrollment);
            }
            catch (InvalidOperationException ex)
            {
                // Student not found
                // Course not found
                // Duplicate enrollment
                return Conflict(ex.Message);
            }
        }

        // GET: api/enrollments/student/5
        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<IEnumerable<EnrollmentReadDto>>> GetStudentEnrollments(int studentId)
        {
            try
            {
                var enrollments = await _enrollmentService.GetStudentEnrollmentsAsync(studentId);

                return Ok(enrollments);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Student not found.");
            }
        }
    }
}