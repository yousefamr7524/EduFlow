using EduFlow.Application.Interfaces.Repositories;
using MediatR;

namespace EduFlow.Infrastructure.Features.Rooms.Queries
{
    public class GetRoomByIdHandler : IRequestHandler<GetRoomByIdQuery, RoomDto>
    {
        private readonly IRoomRepository _roomRepository;

        public GetRoomByIdHandler(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task<RoomDto> Handle(GetRoomByIdQuery request, CancellationToken cancellationToken)
        {
            var room = await _roomRepository.GetByIdAsync(request.Id);

            if (room == null)
                throw new Exception($"Room with Id {request.Id} not found");

            return new RoomDto(room.Id, room.Name, room.Capacity, room.Location, room.IsAvailable);
        }
    }
}