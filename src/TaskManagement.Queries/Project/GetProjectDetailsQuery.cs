using MediatR;
using TaskManagement.DTO.Models.Project;

namespace TaskManagement.Queries.Project;

public record GetProjectDetailsQuery : IRequest<List<ProjectDetailsDto>>;