using MediatR;

namespace StackOverflowLite.Application.Answers;

public class VoteAnswerCommandHandler : IRequestHandler<VoteAnswerCommand, bool>
{
    private readonly IAnswerRepository _repository;

    public VoteAnswerCommandHandler(IAnswerRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(VoteAnswerCommand request, CancellationToken cancellationToken)
    {
        var answer = await _repository.GetByIdAsync(request.AnswerId);
        if (answer == null) return false;

        if (request.IsUpvote)
        {
            answer.Score++;
        }
        else
        {
            answer.Score--;
        }

        await _repository.UpdateAsync(answer);
        return true;
    }
}