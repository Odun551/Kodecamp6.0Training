using StudentRecordsAPI.DTOs;
using StudentRecordsAPI.Models;
using StudentRecordsAPI.Repositories;

namespace StudentRecordsAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<StudentReadDto>> GetAllAsync()
        {
            var students = await _repository.GetAllAsync();

            return students.Select(student => new StudentReadDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                Age = student.Age,
                EnrolmentDate = student.EnrolmentDate
            });
        }

        public async Task<StudentReadDto?> GetByIdAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id);

            if (student == null)
                return null;

            return new StudentReadDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                Age = student.Age,
                EnrolmentDate = student.EnrolmentDate
            };
        }

        public async Task<StudentReadDto> CreateAsync(StudentCreateDto dto)
        {
            var student = new Student
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Age = dto.Age
            };

            var createdStudent = await _repository.AddAsync(student);

            return new StudentReadDto
            {
                Id = createdStudent.Id,
                FullName = createdStudent.FullName,
                Email = createdStudent.Email,
                Age = createdStudent.Age,
                EnrolmentDate = createdStudent.EnrolmentDate
            };
        }

        public async Task<bool> UpdateAsync(int id, StudentUpdateDto dto)
        {
            var student = await _repository.GetByIdAsync(id);

            if (student == null)
                return false;

            student.FullName = dto.FullName;
            student.Email = dto.Email;
            student.Age = dto.Age;

            await _repository.UpdateAsync(student);

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id);

            if (student == null)
                return false;

            await _repository.DeleteAsync(student);

            return true;
        }
    }
}