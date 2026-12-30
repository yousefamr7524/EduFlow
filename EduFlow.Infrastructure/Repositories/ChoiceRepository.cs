using EduFlow.Application.Interfaces.Repositories;
using EduFlow.Domain.Entities;
using EduFlow.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

public class ChoiceRepository : GenericRepository<Choice>, IChoiceRepository
{
    private readonly EduDbContext _context;

    public ChoiceRepository(EduDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Choice>> GetChoicesByQuestionIdAsync(int questionId)
    {
        return await _context.Choices
            .Where(c => c.QuestionId == questionId)
            .ToListAsync();
    }
}