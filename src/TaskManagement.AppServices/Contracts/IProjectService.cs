using TaskManagement.DTO.Models.Project;

namespace TaskManagement.AppServices.Contracts;

public interface IProjectService
{
    Task<List<ProjectDto>> GetProjectsAsync(CancellationToken cancellationToken = default);
    Task<ProjectDto?> GetProjectByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateProjectAsync(CreateProjectRequestDto request, int ownerId, CancellationToken cancellationToken = default);
    Task<bool> UpdateProjectAsync(int id, UpdateProjectRequestDto request, CancellationToken cancellationToken = default);
    Task<bool> DeleteProjectAsync(int id, CancellationToken cancellationToken = default);

    Task<List<ProjectDetailsDto>> GetProjectDetailsAsync(CancellationToken cancellationToken = default);
}