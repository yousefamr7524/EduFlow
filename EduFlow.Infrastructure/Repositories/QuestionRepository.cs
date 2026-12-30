using EduFlow.Application.Interfaces.Repositories;
using EduFlow.Domain.Entities;
using EduFlow.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

public class QuestionRepository : GenericRepository<Question>, IQuestionRepository
{
    private readonly EduDbContext _context;

    public QuestionRepository(EduDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Question>> GetQuestionsByQuizIdAsync(int quizId)
    {
        return await _context.Questions
            .Where(q => q.QuizId == quizId)
            .Include(q => q.Choices)
            .ToListAsync();
    }

    public async Task<Question?> GetQuestionWithChoicesAsync(int questionId)
    {
        return await _context.Questions
            .Include(q => q.Choices)
            .FirstOrDefaultAsync(q => q.Id == questionId);
    }
}