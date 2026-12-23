using MediatR;
using TaskManagement.Infrastructure.Contracts;
using TaskManagement.Resources.Exceptions;

namespace TaskManagement.Command.Project;

public class UpdateProjectCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProjectCommand>
{
    public async Task Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await unitOfWork.Projects.GetByIdAsync(request.Id, cancellationToken);
        if (project is null)
            throw new NotFoundException("Project", request.Id);

        project.Name = request.Name;
        project.Description = request.Description;

        await unitOfWork.SaveChangesAsync(cancellationToken); // EF sees what changed and runs UPDATE

    }
}