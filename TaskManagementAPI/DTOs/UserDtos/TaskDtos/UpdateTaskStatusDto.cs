using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs.TaskDtos
{
    public class UpdateTaskStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}