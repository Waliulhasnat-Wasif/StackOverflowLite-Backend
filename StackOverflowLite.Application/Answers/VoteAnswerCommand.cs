using MediatR;

namespace StackOverflowLite.Application.Answers;

public record VoteAnswerCommand(Guid AnswerId, bool IsUpvote) : IRequest<bool>;