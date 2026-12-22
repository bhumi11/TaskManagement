using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.DTO.Models.Project;
using TaskManagement.Infrastructure.Contracts;

namespace TaskManagement.Queries.Project;

public class GetProjectsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetProjectsQuery, List<ProjectDto>>
{
    public async Task<List<ProjectDto>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        return await unitOfWork.Projects.Query()
            .AsNoTracking()                       // read-only: no change tracking
            .OrderBy(p => p.Name)
            .Select(p => new ProjectDto(p.Id, p.Name, p.Description, p.OwnerId, p.CreatedAt)) // SQL selects only these columns
            .ToListAsync(cancellationToken);
    }
}