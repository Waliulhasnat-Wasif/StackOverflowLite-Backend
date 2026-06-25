using MediatR;
using StackOverflowLite.Application.Questions;

namespace StackOverflowLite.Application.Answers;

public class AcceptAnswerCommandHandler : IRequestHandler<AcceptAnswerCommand, bool>
{
    private readonly IAnswerRepository _answerRepository;
    private readonly IQuestionRepository _questionRepository;


    public AcceptAnswerCommandHandler(IAnswerRepository answerRepository, IQuestionRepository questionRepository)
    {
        _answerRepository = answerRepository;
        _questionRepository = questionRepository;
    }

    public async Task<bool> Handle(AcceptAnswerCommand request, CancellationToken cancellationToken)
    {

        var answer = await _answerRepository.GetByIdAsync(request.AnswerId);
        if (answer == null) return false;


        var question = await _questionRepository.GetByIdAsync(answer.QuestionId);
        if (question == null) return false;

        if (question.AuthorId != request.UserId)
        {
            return false;
        }


        answer.IsAccepted = true;
        await _answerRepository.UpdateAsync(answer);

        return true;
    }
}