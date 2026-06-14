using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.Models;
using TaskManagementAPI.DTOs.TaskDtos;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskDto>>> Get(
        string? status,
        string? priority,
        string? sortBy,
        int page = 1,
        int pageSize = 10)
        {
            var tasks = await _taskService.GetAllAsync(
                status,
                priority,
                sortBy,
                page,
                pageSize);

            return Ok(tasks);
        }

[HttpGet("{id:int}")]
public async Task<ActionResult<TaskDto>> Get(int id)
{
    var task = await _taskService.GetByIdAsync(id);

    if (task == null)
        return NotFound();

    return Ok(task);
}

[HttpPost]
public async Task<ActionResult<TaskDto>> Post(CreateTaskDto dto)
{
    var task = await _taskService.CreateAsync(dto);

    return CreatedAtAction(
        nameof(Get),
        new { id = task.Id },
        task);
}

       [HttpPut("{id:int}")]
public async Task<IActionResult> Put(
    int id,
    UpdateTaskDto dto)
{
    var updated =
        await _taskService.UpdateAsync(id, dto);

    if (!updated)
        return NotFound();

    return NoContent();
}

    [HttpPatch("{id:int}/status")]
public async Task<IActionResult> UpdateStatus(
    int id,
    UpdateTaskStatusDto dto)
{
    var updated =
        await _taskService.UpdateStatusAsync(id, dto);

    if (!updated)
        return NotFound();

    return NoContent();
}


        [HttpDelete("{id:int}")]
public async Task<IActionResult> Delete(int id)
{
    var deleted =
        await _taskService.DeleteAsync(id);

    if (!deleted)
        return NotFound();

    return NoContent();
}
    }
}