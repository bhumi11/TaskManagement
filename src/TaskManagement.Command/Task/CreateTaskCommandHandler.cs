using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Infrastructure.Contracts;
using TaskManagement.Infrastructure.Entities;
using TaskManagement.Resources.Exceptions;

namespace TaskManagement.Command.Tasks;

public class CreateTaskCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateTaskCommand, int>
{
    public async Task<int> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var projectExists = await unitOfWork.Projects.Query()
            .AnyAsync(p => p.Id == request.ProjectId, cancellationToken);
        if (!projectExists)
            throw new NotFoundException("Project", request.ProjectId);

        var task = new TaskItem
        {
            ProjectId = request.ProjectId,
            Title = request.Title,
            Description = request.Description,
            Status = "Todo",               // every new task starts as Todo
            Priority = request.Priority,
            DueDate = request.DueDate,
            AssignedToUserId = request.AssignedToUserId,
            CreatedAt = DateTime.UtcNow
        };

        await unitOfWork.Tasks.AddAsync(task, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return task.Id;
    }
}