using MediatR;

namespace EduFlow.Infrastructure.Features.Rooms.Commands
{
    public record DeleteRoomCommand(int Id) : IRequest<string>;
}