using Microsoft.EntityFrameworkCore;
using To_do.Data;
using To_do.DTO;
using Task = To_do.Models.Task;

namespace To_do.Services.TaskServices;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;
    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskDTO>> GetTasksAsync()
    {
        return await _context.Tasks
            .Select(x => new TaskDTO
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                IsCompleted = x.IsCompleted,
                CreatedAt = x.CreatedAt,
            })
            .ToListAsync();
    }

    public async Task<TaskDTO?> GetTaskAsync(Guid id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return null;
        }

        return new TaskDTO
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            IsCompleted = task.IsCompleted,
            CreatedAt = task.CreatedAt,
        };
    }

    public async Task<TaskDTO> CreateTaskAsync(TaskDTO taskDto)
    {
        var task = new Task
        {
            Title = taskDto.Title,
            Description = taskDto.Description
        };
        
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return new TaskDTO
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            IsCompleted = task.IsCompleted,
            CreatedAt =  task.CreatedAt
        };
    }

    public async Task<bool> UpdateTaskAsync(Guid id, TaskDTO taskDto)
    {
        var task = await _context.Tasks.FindAsync(id);
        
        if (task == null)
        {
            return false;
        }
        
        task.Title = taskDto.Title;
        task.Description = taskDto.Description;
        task.IsCompleted = taskDto.IsCompleted;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTaskAsync(Guid id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return false;
        }
        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }
}