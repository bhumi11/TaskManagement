using TaskManagement.Resources.Utils;

namespace TaskManagement.Api.Models;

public record UserContext(int Id, string Email, string Role)
{
    public bool IsAdmin => Role == AppConstants.Roles.Admin;
}