using StudentRecordsAPI.DTOs.Departments;

namespace StudentRecordsAPI.Services
{
    public interface IDepartmentService
    {
        // Get all departments
        Task<IEnumerable<DepartmentReadDto>> GetAllAsync();

        // Get a department by Id
        Task<DepartmentReadDto?> GetByIdAsync(int id);

        // Create a new department
        Task<DepartmentReadDto> CreateAsync(DepartmentCreateDto dto);
    }
}