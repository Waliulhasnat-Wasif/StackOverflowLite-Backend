using StackOverflowLite.Domain.Entities;

namespace StackOverflowLite.Application.Questions;

public interface IQuestionRepository
{
    Task<Guid> AddAsync(Question question);
    Task<IEnumerable<Question>> GetAllAsync();
    Task<Question?> GetByIdAsync(Guid id);
    Task UpdateAsync(Question question);
}