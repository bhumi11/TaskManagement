namespace TaskManagement.DTO.Models.Auth;
public record AuthResponseDto(string Token, DateTime ExpiresAt, string Email, string FullName, string Role);
