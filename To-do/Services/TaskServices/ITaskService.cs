using To_do.DTO;

namespace To_do.Services.TaskServices;

public interface ITaskService
{
    Task<IEnumerable<TaskDTO>> GetTasksAsync();
    Task<TaskDTO?> GetTaskAsync(Guid id);
    Task<TaskDTO> CreateTaskAsync(TaskDTO taskDto);
    Task<bool> UpdateTaskAsync(Guid id, TaskDTO taskDto);
    Task<bool> DeleteTaskAsync(Guid id);
}