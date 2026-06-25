using StackOverflowLite.Domain.Entities;

namespace StackOverflowLite.Application.Answers;

public interface IAnswerRepository
{
    Task<Guid> AddAsync(Answer answer);
    Task<IEnumerable<Answer>> GetAnswersByQuestionIdAsync(Guid questionId);
    Task<Answer?> GetByIdAsync(Guid id);
    Task UpdateAsync(Answer answer);
}