using StudentRecordsAPI.DTOs.Students;

namespace StudentRecordsAPI.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentReadDto>> GetAllAsync();

        Task<StudentReadDto?> GetByIdAsync(int id);

        Task<StudentReadDto> CreateAsync(StudentCreateDto dto);

        Task<bool> UpdateAsync(int id, StudentUpdateDto dto);

        Task<bool> DeleteAsync(int id);
    }
}