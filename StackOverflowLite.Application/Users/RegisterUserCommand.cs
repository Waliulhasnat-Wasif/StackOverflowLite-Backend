using MediatR;

namespace StackOverflowLite.Application.Users;

public record RegisterUserCommand(string Username, string Email, string Password) : IRequest<bool>;