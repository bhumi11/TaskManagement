using MediatR;
using TaskManagement.DTO.Models.Project;

namespace TaskManagement.Queries.Project;

public record GetProjectsQuery : IRequest<List<ProjectDto>>;