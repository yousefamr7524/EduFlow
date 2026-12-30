using EduFlow.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduFlow.Application.Interfaces.Repositories
{
    public interface IQuestionRepository : IGenericRepository<Question>
    {
        Task<IEnumerable<Question>> GetQuestionsByQuizIdAsync(int quizId);

        Task<Question?> GetQuestionWithChoicesAsync(int questionId);
    }
}