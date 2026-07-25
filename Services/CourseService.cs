using Microsoft.EntityFrameworkCore;
using StudentRecordsAPI.Data;
using StudentRecordsAPI.DTOs.Courses;
using StudentRecordsAPI.Models;

namespace StudentRecordsAPI.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;

        public CourseService(AppDbContext context)
        {
            _context = context;
        }

        // Get all courses
        public async Task<IEnumerable<CourseReadDto>> GetAllAsync()
        {
            var courses = await _context.Courses
                .Include(c => c.Department)
                .ToListAsync();

            return courses.Select(course => new CourseReadDto
            {
                Id = course.Id,
                Title = course.Title,
                Credits = course.Credits,
                DepartmentId = course.DepartmentId,
                DepartmentName = course.Department?.Name ?? string.Empty
            });
        }

        // Get one course
        public async Task<CourseReadDto?> GetByIdAsync(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Department)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                return null;

            return new CourseReadDto
            {
                Id = course.Id,
                Title = course.Title,
                Credits = course.Credits,
                DepartmentId = course.DepartmentId,
                DepartmentName = course.Department?.Name ?? string.Empty
            };
        }

        // Create course
        public async Task<CourseReadDto> CreateAsync(CourseCreateDto dto)
        {
            // Business Rule: Department must exist
            bool departmentExists = await _context.Departments
                .AnyAsync(d => d.Id == dto.DepartmentId);

            if (!departmentExists)
                throw new InvalidOperationException("Department does not exist.");

            var course = new Course
            {
                Title = dto.Title,
                Credits = dto.Credits,
                DepartmentId = dto.DepartmentId
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            var department = await _context.Departments.FindAsync(course.DepartmentId);

            return new CourseReadDto
            {
                Id = course.Id,
                Title = course.Title,
                Credits = course.Credits,
                DepartmentId = course.DepartmentId,
                DepartmentName = department?.Name ?? string.Empty
            };
        }
    }
}