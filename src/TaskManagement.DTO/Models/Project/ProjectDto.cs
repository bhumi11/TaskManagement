namespace TaskManagement.DTO.Models.Project;

public record ProjectDto(int Id, string Name, string? Description, int OwnerId, DateTime CreatedAt);