using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs.TaskDtos
{
    public class TaskDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }

        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}