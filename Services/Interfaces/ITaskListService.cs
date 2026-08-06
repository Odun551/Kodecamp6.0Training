using ToDoApp.Api.DTOs.TaskLists;

namespace ToDoApp.Api.Services.Interfaces
{
    public interface ITaskListService
    {
        Task<IEnumerable<TaskListDto>> GetAllAsync(int userId, bool isAdmin);

        Task<TaskListDto?> GetByIdAsync(int id, int userId, bool isAdmin);

        Task<TaskListDto> CreateAsync(CreateTaskListDto dto, int userId);

        Task<bool> UpdateAsync(int id, UpdateTaskListDto dto, int userId, bool isAdmin);

        Task<bool> DeleteAsync(int id, int userId, bool isAdmin);
    }
}
