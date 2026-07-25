using Microsoft.EntityFrameworkCore;
using StudentRecordsAPI.Data;
using StudentRecordsAPI.DTOs.Departments;
using StudentRecordsAPI.Models;

namespace StudentRecordsAPI.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly AppDbContext _context;

        public DepartmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DepartmentReadDto>> GetAllAsync()
        {
            var departments = await _context.Departments.ToListAsync();

            return departments.Select(d => new DepartmentReadDto
            {
                Id = d.Id,
                Name = d.Name,
                Code = d.Code
            });
        }

        public async Task<DepartmentReadDto?> GetByIdAsync(int id)
        {
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
                return null;

            return new DepartmentReadDto
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code
            };
        }

        public async Task<DepartmentReadDto> CreateAsync(DepartmentCreateDto dto)
        {
            var existingDepartment = await _context.Departments
                .FirstOrDefaultAsync(d => d.Name.ToLower() == dto.Name.ToLower());

            if (existingDepartment != null)
            {
                throw new InvalidOperationException("A department with this name already exists.");
            }

            var department = new Department
            {
                Name = dto.Name,
                Code = dto.Code
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            return new DepartmentReadDto
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code
            };
        }
    }
}