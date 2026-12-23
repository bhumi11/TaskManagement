using MediatR;
using TaskManagement.AppServices.Contracts;
using TaskManagement.DTO.Models.Project;
using TaskManagement.Queries.Project;
using TaskManagement.Command.Project;

namespace TaskManagement.AppServices.Services;

public class ProjectService(IMediator mediator) : IProjectService
{
    public Task<List<ProjectDto>> GetProjectsAsync(CancellationToken cancellationToken = default)
        => mediator.Send(new GetProjectsQuery(), cancellationToken);

    public Task<ProjectDto> GetProjectByIdAsync(int id, CancellationToken cancellationToken = default)
        => mediator.Send(new GetProjectByIdQuery(id), cancellationToken);

    public Task<int> CreateProjectAsync(CreateProjectRequestDto request, int ownerId, CancellationToken cancellationToken = default)
        => mediator.Send(new CreateProjectCommand(request.Name, request.Description, ownerId), cancellationToken);

    public Task UpdateProjectAsync(int id, UpdateProjectRequestDto request, int currentUserId, bool isAdmin, CancellationToken cancellationToken = default)
    => mediator.Send(new UpdateProjectCommand(id, request.Name, request.Description, currentUserId, isAdmin), cancellationToken);

    public Task DeleteProjectAsync(int id, CancellationToken cancellationToken = default)
        => mediator.Send(new DeleteProjectCommand(id), cancellationToken);

    public Task<List<ProjectDetailsDto>> GetProjectDetailsAsync(CancellationToken cancellationToken = default)
    => mediator.Send(new GetProjectDetailsQuery(), cancellationToken);
}