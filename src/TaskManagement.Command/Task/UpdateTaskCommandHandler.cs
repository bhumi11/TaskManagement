using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Infrastructure.Contracts;

namespace TaskManagement.Command.Tasks;

public class UpdateTaskCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateTaskCommand, bool>
{
    public async Task<bool> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        // Tracked (no AsNoTracking) because we are going to change it
        var task = await unitOfWork.Tasks.Query()
            .FirstOrDefaultAsync(t => t.Id == request.Id && t.ProjectId == request.ProjectId, cancellationToken);
        if (task is null)
            return false;

        task.Title = request.Title;
        task.Description = request.Description;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.AssignedToUserId = request.AssignedToUserId;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}