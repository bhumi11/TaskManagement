namespace TaskManagement.DTO.Models.Task;

public record TaskDetailsDto(
    int Id,
    string Title,
    string? Description,
    string Status,
    string Priority,
    DateTime? DueDate,
    int ProjectId,
    string ProjectName,
    int? AssignedToUserId,
    string? AssignedToUserName,
    DateTime CreatedAt);