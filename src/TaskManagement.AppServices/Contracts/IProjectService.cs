using TaskManagement.DTO.Models.Project;

namespace TaskManagement.AppServices.Contracts;

public interface IProjectService
{
    Task<List<ProjectDto>> GetProjectsAsync(CancellationToken cancellationToken = default);
    Task<ProjectDto?> GetProjectByIdAsync(int id, CancellationToken cancellationToken = default);
}