using MediatR;

namespace StackOverflowLite.Application.Users;

public record LoginUserCommand(string Username, string Password) : IRequest<string?>;