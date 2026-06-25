using StackOverflowLite.Application.Answers;
using StackOverflowLite.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace StackOverflowLite.Persistence.Repositories;

public class AnswerRepository : IAnswerRepository
{
    private readonly ApplicationDbContext _context;

    public AnswerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> AddAsync(Answer answer)
    {
        _context.Answers.Add(answer);
        await _context.SaveChangesAsync();
        return answer.Id;
    }

    public async Task<IEnumerable<Answer>> GetAnswersByQuestionIdAsync(Guid questionId)
    {
        return await _context.Answers
            .Where(a => a.QuestionId == questionId)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<Answer?> GetByIdAsync(Guid id)
    {
        return await _context.Answers.FindAsync(id);
    }

    public async Task UpdateAsync(Answer answer)
    {
        _context.Answers.Update(answer);
        await _context.SaveChangesAsync();
    }
}