using EduFlow.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduFlow.Application.Interfaces.Repositories
{
    public interface IQuizRepository : IGenericRepository<Quiz>
    {
        Task<Quiz?> GetQuizWithQuestionsAsync(int quizId);

        Task<bool> IsQuizAvailableAsync(int quizId);

        Task<IEnumerable<Quiz>> GetQuizzesBySessionIdAsync(int sessionId);
        IQueryable<Quiz> GetQueryable();
    }
}