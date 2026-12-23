using TaskManagement.DTO.Models.Task;
using TaskManagement.DTO.Utility;

namespace TaskManagement.AppServices.Contracts;

public interface ITaskService
{
    Task<PagedResult<TaskDto>?> GetTasksAsync(int projectId, TaskQueryParameters parameters, CancellationToken cancellationToken = default);
    Task<TaskDetailsDto?> GetTaskByIdAsync(int projectId, int id, CancellationToken cancellationToken = default);
    Task<int?> CreateTaskAsync(int projectId, CreateTaskRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> UpdateTaskAsync(int projectId, int id, UpdateTaskRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> DeleteTaskAsync(int projectId, int id, CancellationToken cancellationToken = default);
}