using EduFlow.Domain.Entities;
using System.Threading.Tasks;

namespace EduFlow.Application.Interfaces.Repositories
{
    public interface IQuizAttemptRepository : IGenericRepository<QuizAttempt>
    {
        Task<QuizAttempt?> GetAttemptAsync(int quizId, string studentId);

        Task<bool> HasAttemptAsync(int quizId, string studentId);

        Task<QuizAttempt?> GetAttemptWithAnswersAsync(int attemptId);

        Task<int> GetAttemptCountAsync(int quizId, string studentId);
        Task<List<QuizAttempt>> GetByStudentIdAsync(string studentId);

        Task<List<QuizAttempt>> GetResultsByQuizIdAsync(int quizId);

       
    }
}