using MediatR;
using TaskManagement.Infrastructure.Contracts;
using ProjectEntity = TaskManagement.Infrastructure.Entities.Project;

namespace TaskManagement.Command.Project;

public class CreateProjectCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProjectCommand, int>
{
    public async Task<int> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = new ProjectEntity
        {
            Name = request.Name,
            Description = request.Description,
            OwnerId = request.OwnerId,
            CreatedAt = DateTime.UtcNow
        };

        await unitOfWork.Projects.AddAsync(project, cancellationToken); // only marks it as "to be inserted"
        await unitOfWork.SaveChangesAsync(cancellationToken);           // the INSERT runs here

        return project.Id; // EF fills in the Id that SQL Server generated
    }
}