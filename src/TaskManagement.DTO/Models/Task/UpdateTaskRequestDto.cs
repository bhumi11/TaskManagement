namespace TaskManagement.DTO.Models.Task;

public record UpdateTaskRequestDto(
    string Title,
    string? Description,
    string Status,
    string Priority,
    DateTime? DueDate,
    int? AssignedToUserId);