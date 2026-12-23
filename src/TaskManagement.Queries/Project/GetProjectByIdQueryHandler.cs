using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.DTO.Models.Project;
using TaskManagement.Infrastructure.Contracts;
using TaskManagement.Resources.Exceptions;

namespace TaskManagement.Queries.Project;

public class GetProjectByIdQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetProjectByIdQuery, ProjectDto>
{
    public async Task<ProjectDto> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        return await unitOfWork.Projects.Query()
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new ProjectDto(p.Id, p.Name, p.Description, p.OwnerId, p.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken) ?? throw new NotFoundException("Project", request.Id);
    }
}