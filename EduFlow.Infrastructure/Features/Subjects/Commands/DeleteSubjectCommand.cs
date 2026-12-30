using MediatR;

namespace EduFlow.Infrastructure.Features.Subjects.Commands
{
    public record DeleteSubjectCommand(int Id) : IRequest<string>;
}