using MediatR;

namespace StackOverflowLite.Application.Questions;

public class GetAllQuestionsQueryHandler : IRequestHandler<GetAllQuestionsQuery, IEnumerable<QuestionDto>>
{
    private readonly IQuestionRepository _repository;

    public GetAllQuestionsQueryHandler(IQuestionRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<QuestionDto>> Handle(GetAllQuestionsQuery request, CancellationToken cancellationToken)
    {
        var questions = await _repository.GetAllAsync();

        return questions.Select(q => new QuestionDto(
            q.Id, q.Title, q.Description, q.CreatedAt, q.Score,
            q.Tags.Select(t => t.Name).ToList()
        ));
    }
}