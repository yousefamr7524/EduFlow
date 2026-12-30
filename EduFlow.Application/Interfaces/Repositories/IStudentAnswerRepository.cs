using EduFlow.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduFlow.Application.Interfaces.Repositories
{
    public interface IStudentAnswerRepository : IGenericRepository<StudentAnswer>
    {
        Task<StudentAnswer?> GetAnswerAsync(int attemptId, int questionId);

        Task<IEnumerable<StudentAnswer>> GetAnswersByAttemptIdAsync(int attemptId);
    }
}