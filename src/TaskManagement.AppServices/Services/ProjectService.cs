using MediatR;
using TaskManagement.AppServices.Contracts;
using TaskManagement.DTO.Models.Project;
using TaskManagement.Queries.Project;

namespace TaskManagement.AppServices.Services;

public class ProjectService(IMediator mediator) : IProjectService
{
    public Task<List<ProjectDto>> GetProjectsAsync(CancellationToken cancellationToken = default)
        => mediator.Send(new GetProjectsQuery(), cancellationToken);

    public Task<ProjectDto?> GetProjectByIdAsync(int id, CancellationToken cancellationToken = default)
        => mediator.Send(new GetProjectByIdQuery(id), cancellationToken);
}