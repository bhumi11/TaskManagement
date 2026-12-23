using MediatR;
using TaskManagement.Infrastructure.Entities;

namespace TaskManagement.Command.Auth;

public record LoginCommand(string Email, string Password) : IRequest<User>;