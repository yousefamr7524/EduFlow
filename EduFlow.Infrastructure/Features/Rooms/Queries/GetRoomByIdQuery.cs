using MediatR;

namespace EduFlow.Infrastructure.Features.Rooms.Queries
{
    public record GetRoomByIdQuery(int Id) : IRequest<RoomDto>;
}