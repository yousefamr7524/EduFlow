using MediatR;

namespace EduFlow.Infrastructure.Features.Subjects.Commands
{
    public record UpdateSubjectCommand(
        int Id,
        string Name,
        string? Description
    ) : IRequest<string>;
}