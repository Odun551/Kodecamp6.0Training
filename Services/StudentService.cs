using Microsoft.EntityFrameworkCore;
using StudentRecordsAPI.Data;
using StudentRecordsAPI.DTOs.Students;
using StudentRecordsAPI.Models;

namespace StudentRecordsAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        // Get all students
        public async Task<IEnumerable<StudentReadDto>> GetAllAsync()
        {
            var students = await _context.Students
                .Include(s => s.Department)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                .ToListAsync();

            return students.Select(student => new StudentReadDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                Age = student.Age,
                EnrolmentDate = student.EnrolmentDate,
                DepartmentId = student.DepartmentId,
                DepartmentName = student.Department?.Name ?? string.Empty,
                Courses = student.Enrollments
                    .Select(e => e.Course!.Title)
                    .ToList()
            });
        }

        // Get one student
        public async Task<StudentReadDto?> GetByIdAsync(int id)
        {
            var student = await _context.Students
                .Include(s => s.Department)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return null;

            return new StudentReadDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                Age = student.Age,
                EnrolmentDate = student.EnrolmentDate,
                DepartmentId = student.DepartmentId,
                DepartmentName = student.Department?.Name ?? string.Empty,
                Courses = student.Enrollments
                    .Select(e => e.Course!.Title)
                    .ToList()
            };
        }

        // Create student
        public async Task<StudentReadDto> CreateAsync(StudentCreateDto dto)
        {
            // Business Rule: Department must exist
            bool departmentExists = await _context.Departments
                .AnyAsync(d => d.Id == dto.DepartmentId);

            if (!departmentExists)
                throw new InvalidOperationException("Department does not exist.");

            // Business Rule: Enrolment date cannot be in the future
            if (dto.EnrolmentDate > DateTime.Now)
                throw new InvalidOperationException("Enrolment date cannot be in the future.");

            var student = new Student
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Age = dto.Age,
                EnrolmentDate = dto.EnrolmentDate,
                DepartmentId = dto.DepartmentId
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            var department = await _context.Departments.FindAsync(student.DepartmentId);

            return new StudentReadDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                Age = student.Age,
                EnrolmentDate = student.EnrolmentDate,
                DepartmentId = student.DepartmentId,
                DepartmentName = department?.Name ?? string.Empty,
                Courses = new List<string>()
            };
        }

        // Update student
        public async Task<bool> UpdateAsync(int id, StudentUpdateDto dto)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return false;

            // Business Rule: Department must exist
            bool departmentExists = await _context.Departments
                .AnyAsync(d => d.Id == dto.DepartmentId);

            if (!departmentExists)
                throw new InvalidOperationException("Department does not exist.");

            // Business Rule: Enrolment date cannot be in the future
            if (dto.EnrolmentDate > DateTime.Now)
                throw new InvalidOperationException("Enrolment date cannot be in the future.");

            student.FullName = dto.FullName;
            student.Email = dto.Email;
            student.Age = dto.Age;
            student.EnrolmentDate = dto.EnrolmentDate;
            student.DepartmentId = dto.DepartmentId;

            await _context.SaveChangesAsync();

            return true;
        }

        // Delete student
        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return false;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}