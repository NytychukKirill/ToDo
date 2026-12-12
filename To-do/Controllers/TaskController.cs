using Microsoft.AspNetCore.Mvc;
using To_do.DTO;
using To_do.Services.TaskServices;

namespace To_do.Controllers;

[Route("api/tasks")]
[ApiController]
public class TaskController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TaskController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskDTO>>> GetTasks()
    {
        var tasks = await _taskService.GetTasksAsync();
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskDTO>> GetTask(Guid id)
    {
        var task = await _taskService.GetTaskAsync(id);
        if (task == null)
        {
            return NotFound();
        }
        return Ok(task);
    }
    
    [HttpPost]
    public async Task<ActionResult<TaskDTO>> CreateTask(TaskDTO taskDto)
    {
        if (string.IsNullOrWhiteSpace(taskDto.Title))
        {
            return BadRequest("Title is required");
        }
        
        var task = await _taskService.CreateTaskAsync(taskDto);
        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(Guid id, TaskDTO taskDto)
    {
        var IsUpdate = await _taskService.UpdateTaskAsync(id, taskDto);
        if (!IsUpdate)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(Guid id)
    {
        var IsDelete = await _taskService.DeleteTaskAsync(id);
        if (!IsDelete)
        {
            return NotFound();
        }
        return NoContent();
    }
}