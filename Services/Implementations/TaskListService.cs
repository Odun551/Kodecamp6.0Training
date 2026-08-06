using Microsoft.EntityFrameworkCore;
using ToDoApp.Api.Data;
using ToDoApp.Api.DTOs.TaskLists;
using ToDoApp.Api.Models;
using ToDoApp.Api.Services.Interfaces;

namespace ToDoApp.Api.Services.Implementations
{
    public class TaskListService : ITaskListService
    {
        private readonly AppDbContext _context;

        public TaskListService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskListDto>> GetAllAsync(int userId, bool isAdmin)
        {
            var query = _context.TaskLists.AsQueryable();

            if (!isAdmin)
                query = query.Where(x => x.UserId == userId);

            return await query.Select(x => new TaskListDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                CreatedAt = x.CreatedAt,
                UserId = x.UserId
            }).ToListAsync();
        }

        public async Task<TaskListDto?> GetByIdAsync(int id, int userId, bool isAdmin)
        {
            var taskList = await _context.TaskLists.FindAsync(id);

            if (taskList == null)
                return null;

            if (!isAdmin && taskList.UserId != userId)
                return null;

            return new TaskListDto
            {
                Id = taskList.Id,
                Name = taskList.Name,
                Description = taskList.Description,
                CreatedAt = taskList.CreatedAt,
                UserId = taskList.UserId
            };
        }

        public async Task<TaskListDto> CreateAsync(CreateTaskListDto dto, int userId)
        {
            var taskList = new TaskList
            {
                Name = dto.Name,
                Description = dto.Description,
                UserId = userId,
                CreatedAt = DateTime.Now
            };

            _context.TaskLists.Add(taskList);

            await _context.SaveChangesAsync();

            return new TaskListDto
            {
                Id = taskList.Id,
                Name = taskList.Name,
                Description = taskList.Description,
                CreatedAt = taskList.CreatedAt,
                UserId = taskList.UserId
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdateTaskListDto dto, int userId, bool isAdmin)
        {
            var taskList = await _context.TaskLists.FindAsync(id);

            if (taskList == null)
                return false;

            if (!isAdmin && taskList.UserId != userId)
                return false;

            taskList.Name = dto.Name;
            taskList.Description = dto.Description;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id, int userId, bool isAdmin)
        {
            var taskList = await _context.TaskLists.FindAsync(id);

            if (taskList == null)
                return false;

            if (!isAdmin && taskList.UserId != userId)
                return false;

            _context.TaskLists.Remove(taskList);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
