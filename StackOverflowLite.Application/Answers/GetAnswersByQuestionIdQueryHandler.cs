using MediatR;

namespace StackOverflowLite.Application.Answers;

public class GetAnswersByQuestionIdQueryHandler : IRequestHandler<GetAnswersByQuestionIdQuery, IEnumerable<AnswerDto>>
{
    private readonly IAnswerRepository _repository;

    public GetAnswersByQuestionIdQueryHandler(IAnswerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<AnswerDto>> Handle(GetAnswersByQuestionIdQuery request, CancellationToken cancellationToken)
    {
        var answers = await _repository.GetAnswersByQuestionIdAsync(request.QuestionId);

        return answers.Select(a => new AnswerDto(a.Id, a.Content, a.CreatedAt, a.IsAccepted, a.Score));
    }
}