using TaskManagement.DTO.Models.Task;

namespace TaskManagement.DTO.Models.Project;

public record ProjectDetailsDto(
    int Id,
    string Name,
    string? Description,
    int OwnerId,
    DateTime CreatedAt,
    IReadOnlyList<TaskDto> Tasks);