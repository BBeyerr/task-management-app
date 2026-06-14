namespace TaskManagementAPI.DTOs.TaskDtos
{
    public class UpdateTaskDto
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }
        public int UserId { get; set; }
    }
}