using MediatR;

namespace StackOverflowLite.Application.Questions;

public record QuestionDto(Guid Id, string Title, string Description, DateTime CreatedAt, int Score, List<string> Tags);
public record GetAllQuestionsQuery() : IRequest<IEnumerable<QuestionDto>>;