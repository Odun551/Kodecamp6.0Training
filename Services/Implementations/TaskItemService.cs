using Microsoft.EntityFrameworkCore;
using ToDoApp.Api.Data;
using ToDoApp.Api.DTOs.TaskItems;
using ToDoApp.Api.Models;
using ToDoApp.Api.Services.Interfaces;

namespace ToDoApp.Api.Services.Implementations
{
    public class TaskItemService : ITaskItemService
    {
        private readonly AppDbContext _context;

        public TaskItemService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItemDto>> GetAllAsync(int listId, int userId, bool isAdmin)
        {
            var query = _context.TaskItems
                .Include(t => t.TaskList)
                .Include(t => t.TaskTags)
                .ThenInclude(tt => tt.Tag)
                .Where(t => t.TaskListId == listId);

            if (!isAdmin)
            {
                query = query.Where(t => t.TaskList.UserId == userId);
            }

            return await query.Select(t => new TaskItemDto
            {
                Id = t.Id,
                Title = t.Title,
                Notes = t.Notes,
                DueDate = t.DueDate,
                Priority = t.Priority,
                IsCompleted = t.IsCompleted,
                TaskListId = t.TaskListId,
                TaskListName = t.TaskList.Name,
                Tags = t.TaskTags.Select(x => x.Tag.Name).ToList()
            }).ToListAsync();
        }

        public async Task<TaskItemDto?> GetByIdAsync(int id, int userId, bool isAdmin)
        {
            var task = await _context.TaskItems
                .Include(t => t.TaskList)
                .Include(t => t.TaskTags)
                .ThenInclude(tt => tt.Tag)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return null;

            if (!isAdmin && task.TaskList.UserId != userId)
                return null;

            return new TaskItemDto
            {
                Id = task.Id,
                Title = task.Title,
                Notes = task.Notes,
                DueDate = task.DueDate,
                Priority = task.Priority,
                IsCompleted = task.IsCompleted,
                TaskListId = task.TaskListId,
                TaskListName = task.TaskList.Name,
                Tags = task.TaskTags.Select(x => x.Tag.Name).ToList()
            };
        }
        public async Task<TaskItemDto?> CreateAsync(CreateTaskItemDto dto, int userId, bool isAdmin)
        {
            if (dto.DueDate < DateTime.Now.Date)
                return null;

            var taskList = await _context.TaskLists
                .FirstOrDefaultAsync(t => t.Id == dto.TaskListId);

            if (taskList == null)
                return null;

            if (!isAdmin && taskList.UserId != userId)
                return null;

            var task = new TaskItem
            {
                Title = dto.Title,
                Notes = dto.Notes,
                DueDate = dto.DueDate,
                Priority = dto.Priority,
                TaskListId = dto.TaskListId,
                IsCompleted = false
            };

            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();

            return new TaskItemDto
            {
                Id = task.Id,
                Title = task.Title,
                Notes = task.Notes,
                DueDate = task.DueDate,
                Priority = task.Priority,
                IsCompleted = task.IsCompleted,
                TaskListId = task.TaskListId,
                TaskListName = taskList.Name,
                Tags = new List<string>()
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdateTaskItemDto dto, int userId, bool isAdmin)
        {
            var task = await _context.TaskItems
                .Include(t => t.TaskList)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return false;

            if (!isAdmin && task.TaskList.UserId != userId)
                return false;

            if (dto.DueDate < DateTime.Now.Date)
                return false;

            task.Title = dto.Title;
            task.Notes = dto.Notes;
            task.DueDate = dto.DueDate;
            task.Priority = dto.Priority;
            task.IsCompleted = dto.IsCompleted;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id, int userId, bool isAdmin)
        {
            var task = await _context.TaskItems
                .Include(t => t.TaskList)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return false;

            if (!isAdmin && task.TaskList.UserId != userId)
                return false;

            _context.TaskItems.Remove(task);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}