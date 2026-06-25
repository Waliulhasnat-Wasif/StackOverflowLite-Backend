using Microsoft.EntityFrameworkCore;
using StackOverflowLite.Application.Questions;
using StackOverflowLite.Domain.Entities;

namespace StackOverflowLite.Persistence.Repositories;

public class QuestionRepository : IQuestionRepository
{
    private readonly ApplicationDbContext _context;

    public QuestionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> AddAsync(Question question)
    {
        _context.Questions.Add(question);
        await _context.SaveChangesAsync();
        return question.Id;
    }

    public async Task<IEnumerable<Question>> GetAllAsync()
    {
        return await _context.Questions.Include(q => q.Tags).OrderByDescending(q => q.CreatedAt).ToListAsync();
    }

    public async Task<Question?> GetByIdAsync(Guid id)
    {
        return await _context.Questions.FindAsync(id);
    }

    public async Task UpdateAsync(Question question)
    {
        _context.Questions.Update(question);
        await _context.SaveChangesAsync();
    }
}