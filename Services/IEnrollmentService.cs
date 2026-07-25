using StudentRecordsAPI.DTOs.Enrollments;

namespace StudentRecordsAPI.Services
{
    public interface IEnrollmentService
    {
        Task<IEnumerable<EnrollmentReadDto>> GetStudentEnrollmentsAsync(int studentId);

        Task<EnrollmentReadDto> CreateAsync(EnrollmentCreateDto dto);
    }
}
