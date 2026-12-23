using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Infrastructure.Contracts;
using TaskManagement.Resources.Exceptions;

namespace TaskManagement.Command.Tasks;

public class DeleteTaskCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteTaskCommand>
{
    public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await unitOfWork.Tasks.Query()
            .FirstOrDefaultAsync(t => t.Id == request.Id && t.ProjectId == request.ProjectId, cancellationToken);
        if (task is null)
            throw new NotFoundException("Project", request.Id);

        unitOfWork.Tasks.Remove(task);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}