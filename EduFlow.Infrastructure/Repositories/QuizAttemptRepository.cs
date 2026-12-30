using EduFlow.Application.Interfaces.Repositories;
using EduFlow.Domain.Entities;
using EduFlow.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

public class QuizAttemptRepository : GenericRepository<QuizAttempt>, IQuizAttemptRepository
{
    private readonly EduDbContext _context;

    public QuizAttemptRepository(EduDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<QuizAttempt?> GetAttemptAsync(int quizId, string studentId)
    {
        return await _context.QuizAttempts
            .FirstOrDefaultAsync(a => a.QuizId == quizId && a.StudentId == studentId);
    }

    public async Task<bool> HasAttemptAsync(int quizId, string studentId)
    {
        return await _context.QuizAttempts
            .AnyAsync(a => a.QuizId == quizId && a.StudentId == studentId);
    }

    public async Task<QuizAttempt> GetAttemptWithAnswersAsync(int attemptId)
    {
        return await _context.QuizAttempts
            .Include(x => x.Answers)
                .ThenInclude(a => a.SelectedChoice)
            .Include(x => x.Answers)
                .ThenInclude(a => a.Question)
            .FirstOrDefaultAsync(x => x.Id == attemptId);
    }

    public async Task<int> GetAttemptCountAsync(int quizId, string studentId)
    {
        return await _context.QuizAttempts
            .CountAsync(a => a.QuizId == quizId && a.StudentId == studentId);
    }
    public async Task<List<QuizAttempt>> GetByStudentIdAsync(string studentId)
    {
        return await _context.QuizAttempts
            .Where(x => x.StudentId == studentId)
            .ToListAsync();
    }

    // 📊 كل نتائج Quiz
    public async Task<List<QuizAttempt>> GetResultsByQuizIdAsync(int quizId)
    {
        return await _context.QuizAttempts
            .Include(x => x.Student)
            .Where(x => x.QuizId == quizId && x.IsSubmitted)
            .ToListAsync();
    }

  
}
