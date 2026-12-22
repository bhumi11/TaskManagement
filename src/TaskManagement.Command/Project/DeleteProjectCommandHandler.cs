using MediatR;
using TaskManagement.Infrastructure.Contracts;

namespace TaskManagement.Command.Project;

public class DeleteProjectCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteProjectCommand, bool>
{
    public async Task<bool> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await unitOfWork.Projects.GetByIdAsync(request.Id, cancellationToken);
        if (project is null)
            return false;

        unitOfWork.Projects.Remove(project);
        await unitOfWork.SaveChangesAsync(cancellationToken); // DELETE; SQL Server's ON DELETE CASCADE removes its tasks
        return true;
    }
}