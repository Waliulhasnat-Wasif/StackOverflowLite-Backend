using MediatR;

namespace StackOverflowLite.Application.Questions;

public class VoteQuestionCommandHandler : IRequestHandler<VoteQuestionCommand, bool>
{
    private readonly IQuestionRepository _repository;

    public VoteQuestionCommandHandler(IQuestionRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(VoteQuestionCommand request, CancellationToken cancellationToken)
    {
        var question = await _repository.GetByIdAsync(request.QuestionId);
        if (question == null) return false;

        if (request.IsUpvote)
        {
            question.Score++;
        }
        else
        {
            question.Score--;
        }

        await _repository.UpdateAsync(question);
        return true;
    }
}