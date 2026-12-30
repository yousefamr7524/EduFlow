using MediatR;

namespace EduFlow.Infrastructure.Features.Subjects.Queries
{
    public record GetSubjectByIdQuery(int Id) : IRequest<SubjectDto>;
}