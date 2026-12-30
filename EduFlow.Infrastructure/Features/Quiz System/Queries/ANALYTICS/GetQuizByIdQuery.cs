using MediatR;
using EduFlow.Infrastructure.Features.QuizSystem.Query.Dtos;

namespace EduFlow.Infrastructure.Features.QuizSystem.Query
{
    public record GetQuizByIdQuery(int QuizId) : IRequest<QuizDto>;
}