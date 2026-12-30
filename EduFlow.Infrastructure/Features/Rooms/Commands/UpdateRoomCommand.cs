using MediatR;

namespace EduFlow.Infrastructure.Features.Rooms.Commands
{
    public record UpdateRoomCommand(
        int Id,
        string Name,
        int Capacity,
        string? Location,
        bool IsAvailable
    ) : IRequest<string>;
}