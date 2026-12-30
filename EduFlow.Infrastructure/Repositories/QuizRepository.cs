using EduFlow.Application.Interfaces.Repositories;
using EduFlow.Domain.Entities;
using EduFlow.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

public class QuizRepository : GenericRepository<Quiz>, IQuizRepository
{
    private readonly EduDbContext _context;

    public QuizRepository(EduDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Quiz?> GetQuizWithQuestionsAsync(int quizId)
    {
        return await _context.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Choices)
            .FirstOrDefaultAsync(q => q.Id == quizId);
    }

    public async Task<bool> IsQuizAvailableAsync(int quizId)
    {
        return await _context.Quizzes
            .AnyAsync(q => q.Id == quizId && q.IsPublished);
    }

    public async Task<IEnumerable<Quiz>> GetQuizzesBySessionIdAsync(int sessionId)
    {
        return await _context.Quizzes
            .Where(q => q.SessionId == sessionId)
            .ToListAsync();
    }
    public IQueryable<Quiz> GetQueryable()
    {
        return _context.Quizzes;
    }
}