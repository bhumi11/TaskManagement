using MediatR;
using TaskManagement.DTO.Models.Project;

namespace TaskManagement.Queries.Project;

public record GetProjectByIdQuery(int Id) : IRequest<ProjectDto?>;