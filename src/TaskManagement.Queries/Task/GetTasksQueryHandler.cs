using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.DTO.Models.Task;
using TaskManagement.DTO.Utility;
using TaskManagement.Infrastructure.Contracts;
using TaskManagement.Resources.Exceptions;

namespace TaskManagement.Queries.Tasks;

public class GetTasksQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetTasksQuery, PagedResult<TaskDto>>
{
    public async Task<PagedResult<TaskDto>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
        var projectExists = await unitOfWork.Projects.Query()
            .AnyAsync(p => p.Id == request.ProjectId, cancellationToken);
        if (!projectExists)
           throw new NotFoundException("Project", request.ProjectId);

        // 1. Build the query. Nothing runs yet (deferred execution).
        var query = unitOfWork.Tasks.Query()
            .AsNoTracking()
            .Where(t => t.ProjectId == request.ProjectId);

        // 2. Optional filter, added only if a status was given
        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(t => t.Status == request.Status);

        // 3. Total BEFORE paging: SELECT COUNT(*) ...
        var totalCount = await query.CountAsync(cancellationToken);

        // 4. One page: ORDER BY ... OFFSET ... FETCH NEXT ...
        var items = await query
            .OrderBy(t => t.Id)                                    // order first, or pages are unstable
            .Skip((request.PageNumber - 1) * request.PageSize)     // skip earlier pages
            .Take(request.PageSize)                                // take one page
            .Select(t => new TaskDto(
                t.Id, t.Title, t.Description, t.Status, t.Priority,
                t.DueDate, t.ProjectId, t.AssignedToUserId, t.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<TaskDto>(items, request.PageNumber, request.PageSize, totalCount);
    }
}