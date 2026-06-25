using MediatR;

namespace StackOverflowLite.Application.Answers;

public record AnswerDto(Guid Id, string Content, DateTime CreatedAt, bool IsAccepted, int Score);

public record GetAnswersByQuestionIdQuery(Guid QuestionId) : IRequest<IEnumerable<AnswerDto>>;
