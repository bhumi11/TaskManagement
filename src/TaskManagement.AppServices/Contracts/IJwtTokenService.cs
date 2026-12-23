using TaskManagement.Infrastructure.Entities;

namespace TaskManagement.AppServices.Contracts;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user);
}