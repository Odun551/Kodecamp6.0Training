using Microsoft.EntityFrameworkCore;
using StudentRecordsAPI.Data;
using StudentRecordsAPI.DTOs.Enrollments;
using StudentRecordsAPI.Models;

namespace StudentRecordsAPI.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly AppDbContext _context;

        public EnrollmentService(AppDbContext context)
        {
            _context = context;
        }

        // Get all enrollments for a student
        public async Task<IEnumerable<EnrollmentReadDto>> GetStudentEnrollmentsAsync(int studentId)
        {
            var studentExists = await _context.Students.AnyAsync(s => s.Id == studentId);

            if (!studentExists)
                throw new KeyNotFoundException("Student not found.");

            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Where(e => e.StudentId == studentId)
                .ToListAsync();

            return enrollments.Select(e => new EnrollmentReadDto
            {
                Id = e.Id,
                StudentId = e.StudentId,
                StudentName = e.Student?.FullName ?? string.Empty,
                CourseId = e.CourseId,
                CourseTitle = e.Course?.Title ?? string.Empty,
                EnrollmentDate = e.EnrollmentDate,
                Grade = e.Grade
            });
        }

        // Create Enrollment
        public async Task<EnrollmentReadDto> CreateAsync(EnrollmentCreateDto dto)
        {
            // Student must exist
            if (!await _context.Students.AnyAsync(s => s.Id == dto.StudentId))
                throw new InvalidOperationException("Student does not exist.");

            // Course must exist
            if (!await _context.Courses.AnyAsync(c => c.Id == dto.CourseId))
                throw new InvalidOperationException("Course does not exist.");

            // Prevent duplicate enrollment
            bool exists = await _context.Enrollments.AnyAsync(e =>
                e.StudentId == dto.StudentId &&
                e.CourseId == dto.CourseId);

            if (exists)
                throw new InvalidOperationException("Student is already enrolled in this course.");

            var enrollment = new Enrollment
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                EnrollmentDate = dto.EnrollmentDate,
                Grade = dto.Grade
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            var student = await _context.Students.FindAsync(dto.StudentId);
            var course = await _context.Courses.FindAsync(dto.CourseId);

            return new EnrollmentReadDto
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                StudentName = student?.FullName ?? string.Empty,
                CourseId = enrollment.CourseId,
                CourseTitle = course?.Title ?? string.Empty,
                EnrollmentDate = enrollment.EnrollmentDate,
                Grade = enrollment.Grade
            };
        }
    }
}