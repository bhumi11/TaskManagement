namespace TaskManagement.DTO.Models.Task;

public record CreateTaskRequestDto(
    // int ProjectId,
    string Title,
    string? Description,
    string Priority,
    DateTime? DueDate,
    int? AssignedToUserId);