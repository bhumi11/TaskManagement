using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Infrastructure.Contracts;

namespace TaskManagement.Command.Tasks;

public class DeleteTaskCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTaskCommand, bool>
{
    public async Task<bool> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await unitOfWork.Tasks.Query()
            .FirstOrDefaultAsync(t => t.Id == request.Id && t.ProjectId == request.ProjectId, cancellationToken);
        if (task is null)
            return false;

        unitOfWork.Tasks.Remove(task);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}