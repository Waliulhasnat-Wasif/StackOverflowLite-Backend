using MediatR;

namespace StackOverflowLite.Application.Questions;

public record CreateQuestionCommand(string Title, string Description, string AuthorId, List<string> Tags) : IRequest<Guid>;