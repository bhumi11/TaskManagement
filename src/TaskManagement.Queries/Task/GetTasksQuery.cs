using MediatR;
using TaskManagement.DTO.Models.Task;
using TaskManagement.DTO.Utility;

namespace TaskManagement.Queries.Tasks;

// Returns null if the project does not exist (→ 404)
public record GetTasksQuery(int ProjectId, string? Status, int PageNumber, int PageSize)
    : IRequest<PagedResult<TaskDto>?>;