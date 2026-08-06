using ToDoApp.Api.DTOs.TaskItems;

namespace ToDoApp.Api.Services.Interfaces
{
    public interface ITaskItemService
    {
        Task<IEnumerable<TaskItemDto>> GetAllAsync(int listId, int userId, bool isAdmin);

        Task<TaskItemDto?> GetByIdAsync(int id, int userId, bool isAdmin);

        Task<TaskItemDto?> CreateAsync(CreateTaskItemDto dto, int userId, bool isAdmin);

        Task<bool> UpdateAsync(int id, UpdateTaskItemDto dto, int userId, bool isAdmin);

        Task<bool> DeleteAsync(int id, int userId, bool isAdmin);
    }
}