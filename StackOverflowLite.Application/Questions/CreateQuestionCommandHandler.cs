using MediatR;
using StackOverflowLite.Domain.Entities;

namespace StackOverflowLite.Application.Questions;

public class CreateQuestionCommandHandler : IRequestHandler<CreateQuestionCommand, Guid>
{
    private readonly IQuestionRepository _repository;

    public CreateQuestionCommandHandler(IQuestionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateQuestionCommand request, CancellationToken cancellationToken)
    {
        var question = new Question
        {
            Title = request.Title,
            Description = request.Description,
            AuthorId = request.AuthorId,
            CreatedAt = DateTime.UtcNow,
            Tags = request.Tags.Select(t => new Tag { Name = t }).ToList()
        };

        return await _repository.AddAsync(question);
    }
}