using EduFlow.Application.Interfaces.Repositories;
using EduFlow.Domain.Entities;
using EduFlow.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

public class StudentAnswerRepository : GenericRepository<StudentAnswer>, IStudentAnswerRepository
{
    private readonly EduDbContext _context;

    public StudentAnswerRepository(EduDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<StudentAnswer?> GetAnswerAsync(int attemptId, int questionId)
    {
        return await _context.StudentAnswers
            .FirstOrDefaultAsync(a => a.AttemptId == attemptId && a.QuestionId == questionId);
    }

    public async Task<IEnumerable<StudentAnswer>> GetAnswersByAttemptIdAsync(int attemptId)
    {
        return await _context.StudentAnswers
            .Where(a => a.AttemptId == attemptId)
            .Include(a => a.Question)
            .Include(a => a.SelectedChoice)
            .ToListAsync();
    }
}