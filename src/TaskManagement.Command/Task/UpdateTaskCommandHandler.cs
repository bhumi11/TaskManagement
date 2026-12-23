using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Infrastructure.Contracts;
using TaskManagement.Resources.Exceptions;

namespace TaskManagement.Command.Tasks;

public class UpdateTaskCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateTaskCommand>
{
    public async Task Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        // Tracked (no AsNoTracking) because we are going to change it
        var task = await unitOfWork.Tasks.Query()
            .FirstOrDefaultAsync(t => t.Id == request.Id && t.ProjectId == request.ProjectId, cancellationToken);
        if (task is null)
            throw new NotFoundException("Project", request.Id);

        task.Title = request.Title;
        task.Description = request.Description;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.AssignedToUserId = request.AssignedToUserId;

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}