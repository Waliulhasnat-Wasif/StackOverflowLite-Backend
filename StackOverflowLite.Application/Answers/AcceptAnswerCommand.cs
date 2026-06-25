using MediatR;

namespace StackOverflowLite.Application.Answers;

public record AcceptAnswerCommand(Guid AnswerId, string UserId) : IRequest<bool>;