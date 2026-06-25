using MediatR;
using StackOverflowLite.Domain.Entities;

namespace StackOverflowLite.Application.Answers;

public class CreateAnswerCommandHandler : IRequestHandler<CreateAnswerCommand, Guid>
{
    private readonly IAnswerRepository _repository;

    public CreateAnswerCommandHandler(IAnswerRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateAnswerCommand request, CancellationToken cancellationToken)
    {
        var answer = new Answer
        {
            QuestionId = request.QuestionId, // কোন প্রশ্নের উত্তর দিচ্ছে সেটা ট্র্যাক করা
            Content = request.Content,
            AuthorId = request.AuthorId,
            CreatedAt = DateTime.UtcNow,
            IsAccepted = false // প্রথমে উত্তর দিলে সেটা accepted থাকে না
        };

        return await _repository.AddAsync(answer);
    }
}