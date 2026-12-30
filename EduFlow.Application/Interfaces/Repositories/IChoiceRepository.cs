using EduFlow.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduFlow.Application.Interfaces.Repositories
{
    public interface IChoiceRepository : IGenericRepository<Choice>
    {
        Task<IEnumerable<Choice>> GetChoicesByQuestionIdAsync(int questionId);
    }
}