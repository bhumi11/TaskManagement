namespace TaskManagement.DTO.Models.Task;

public record TaskDto(
    int Id,
    string Title,
    string? Description,
    string Status,
    string Priority,
    DateTime? DueDate,
    int ProjectId,
    int? AssignedToUserId,
    DateTime CreatedAt);