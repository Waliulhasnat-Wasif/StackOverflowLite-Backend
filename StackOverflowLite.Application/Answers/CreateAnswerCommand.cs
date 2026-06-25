using MediatR;

namespace StackOverflowLite.Application.Answers;

public record CreateAnswerCommand(Guid QuestionId, string Content, string AuthorId) : IRequest<Guid>;