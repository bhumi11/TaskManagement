using MediatR;
using TaskManagement.Infrastructure.Contracts;

namespace TaskManagement.Command.Project;

public class UpdateProjectCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProjectCommand, bool>
{
    public async Task<bool> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await unitOfWork.Projects.GetByIdAsync(request.Id, cancellationToken);
        if (project is null)
            return false;

        project.Name = request.Name;
        project.Description = request.Description;

        await unitOfWork.SaveChangesAsync(cancellationToken); // EF sees what changed and runs UPDATE
        return true;
    }
}