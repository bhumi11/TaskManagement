using TaskManagement.DTO.Models.Auth;

namespace TaskManagement.AppServices.Contracts;

public interface IAuthService
{
    Task<int> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}