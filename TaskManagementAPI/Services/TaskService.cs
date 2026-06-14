using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs.TaskDtos;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskDto>> GetAllAsync(
    string? status,
    string? priority,
    string? sortBy,
    int page,
    int pageSize)
{
    var query = _context.Tasks.AsQueryable();

    if (!string.IsNullOrWhiteSpace(status))
    {
        query = query.Where(t => t.Status == status);
    }

    if (!string.IsNullOrWhiteSpace(priority))
    {
        query = query.Where(t => t.Priority == priority);
    }

    if (!string.IsNullOrWhiteSpace(sortBy))
    {
        switch (sortBy.ToLower())
        {
            case "duedate":
                query = query.OrderBy(t => t.DueDate);
                break;

            case "createdat":
                query = query.OrderBy(t => t.CreatedAt);
                break;

            case "priority":
                query = query.OrderBy(t => t.Priority);
                break;
        }
    }

    query = query
        .Skip((page - 1) * pageSize)
        .Take(pageSize);

    return await query
        .Select(t => new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            Priority = t.Priority,
            DueDate = t.DueDate,
            UserId = t.UserId,
            CreatedAt = t.CreatedAt
        })
        .ToListAsync();
}

        public async Task<TaskDto?> GetByIdAsync(int id)
        {
            return await _context.Tasks
                .Where(t => t.Id == id)
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    Priority = t.Priority,
                    DueDate = t.DueDate,
                    UserId = t.UserId,
                    CreatedAt = t.CreatedAt
                })
                .FirstOrDefaultAsync();
        }

        public async Task<TaskDto> CreateAsync(CreateTaskDto dto)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                UserId = dto.UserId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);

            await _context.SaveChangesAsync();

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate,
                UserId = task.UserId,
                CreatedAt = task.CreatedAt
            };
        }
    public async Task<bool> UpdateAsync(
    int id,
    UpdateTaskDto dto)
{
    var task = await _context.Tasks.FindAsync(id);

    if (task == null)
        return false;

    task.Title = dto.Title;
    task.Description = dto.Description;
    task.Status = dto.Status;
    task.Priority = dto.Priority;
    task.DueDate = dto.DueDate;
    task.UserId = dto.UserId;

    await _context.SaveChangesAsync();

    return true;
}

        public async Task<bool> UpdateStatusAsync(
    int id,
    UpdateTaskStatusDto dto)
{
    var task = await _context.Tasks.FindAsync(id);

    if (task == null)
        return false;

    bool validTransition = false;

    if (task.Status == "Pending")
    {
        validTransition =
            dto.Status == "InProgress" ||
            dto.Status == "Cancelled";
    }
    else if (task.Status == "InProgress")
    {
        validTransition =
            dto.Status == "Completed" ||
            dto.Status == "Cancelled";
    }

    if (!validTransition)
    {
        throw new Exception(
            $"Invalid transition from {task.Status} to {dto.Status}");
    }

    task.Status = dto.Status;

    await _context.SaveChangesAsync();

    return true;
}
        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
                return false;

            _context.Tasks.Remove(task);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}