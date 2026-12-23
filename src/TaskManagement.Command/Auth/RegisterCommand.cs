using MediatR;

namespace TaskManagement.Command.Auth;

// Returns the id of the new user
public record RegisterCommand(string FullName, string Email, string Password) : IRequest<int>;