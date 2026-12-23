using MediatR;
using TaskManagement.AppServices.Contracts;
using TaskManagement.Command.Tasks;
using TaskManagement.DTO.Models.Task;
using TaskManagement.DTO.Utility;
using TaskManagement.Queries.Tasks;

namespace TaskManagement.AppServices.Services;

public class TaskService(IMediator mediator) : ITaskService
{
    public Task<PagedResult<TaskDto>?> GetTasksAsync(int projectId, TaskQueryParameters parameters, CancellationToken cancellationToken = default)
        => mediator.Send(new GetTasksQuery(projectId, parameters.Status, parameters.PageNumber, parameters.PageSize), cancellationToken);

    public Task<TaskDetailsDto?> GetTaskByIdAsync(int projectId, int id, CancellationToken cancellationToken = default)
        => mediator.Send(new GetTaskByIdQuery(projectId, id), cancellationToken);

    public Task<int?> CreateTaskAsync(int projectId, CreateTaskRequestDto request, CancellationToken cancellationToken = default)
        => mediator.Send(new CreateTaskCommand(projectId, request.Title, request.Description,
            request.Priority, request.DueDate, request.AssignedToUserId), cancellationToken);

    public Task<bool> UpdateTaskAsync(int projectId, int id, UpdateTaskRequestDto request, CancellationToken cancellationToken = default)
        => mediator.Send(new UpdateTaskCommand(projectId, id, request.Title, request.Description,
            request.Status, request.Priority, request.DueDate, request.AssignedToUserId), cancellationToken);

    public Task<bool> DeleteTaskAsync(int projectId, int id, CancellationToken cancellationToken = default)
        => mediator.Send(new DeleteTaskCommand(projectId, id), cancellationToken);
}