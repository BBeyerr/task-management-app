using TaskManagementAPI.DTOs.TaskDtos;

namespace TaskManagementAPI.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetAllAsync(
            string? status,
            string? priority,
            string? sortBy,
            int page,
            int pageSize);

        Task<TaskDto?> GetByIdAsync(int id);

        Task<TaskDto> CreateAsync(CreateTaskDto dto);

        Task<bool> UpdateAsync(int id, UpdateTaskDto dto);

        Task<bool> DeleteAsync(int id);

        Task<bool> UpdateStatusAsync(
            int id,
            UpdateTaskStatusDto dto);
    }
}