using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.DTO.Models.Task;
using TaskManagement.Infrastructure.Contracts;
using TaskManagement.Resources.Exceptions;

namespace TaskManagement.Queries.Tasks;

public class GetTaskByIdQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetTaskByIdQuery, TaskDetailsDto>
{
    public async Task<TaskDetailsDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        return await unitOfWork.Tasks.Query()
            .AsNoTracking()
            .Where(t => t.Id == request.Id && t.ProjectId == request.ProjectId)
            .Select(t => new TaskDetailsDto(
                t.Id, t.Title, t.Description, t.Status, t.Priority, t.DueDate,
                t.ProjectId,
                t.Project.Name,                                                     // JOIN Projects
                t.AssignedToUserId,
                t.AssignedToUser != null ? t.AssignedToUser.FullName : null,        // LEFT JOIN Users
                t.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken)  ?? throw new NotFoundException("Project", request.Id);
    }
}