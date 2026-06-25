using MediatR;

namespace StackOverflowLite.Application.Questions;

public record VoteQuestionCommand(Guid QuestionId, bool IsUpvote) : IRequest<bool>;