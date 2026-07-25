using StudentRecordsAPI.DTOs.Courses;

namespace StudentRecordsAPI.Services
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseReadDto>> GetAllAsync();

        Task<CourseReadDto?> GetByIdAsync(int id);

        Task<CourseReadDto> CreateAsync(CourseCreateDto dto);
    }
}